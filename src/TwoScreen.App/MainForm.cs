using System.ComponentModel;
using System.Net;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using TwoScreen.Core.Configuration;
using TwoScreen.Core.Devices;
using TwoScreen.Core.Networking;
using TwoScreen.Core.Protocol;
using static TwoScreen.Core.Constants;


namespace TwoScreen.App;

public partial class MainForm : Form
{
    private readonly CancellationTokenSource cancellationTokenSource = new();
    private readonly BindingList<DiscoveredDevice> devices = new BindingList<DiscoveredDevice>();
    private static readonly DeviceIdentity deviceIdentity = DeviceIdentity.LoadOrCreate();
    public MainForm()
    {
        InitializeComponent();
        AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;
        AppNotificationManager.Default.Register();

    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);

        try
        {
            await DiscoveryLoop(cancellationTokenSource.Token);
        }
        catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
        {
            // end handeling
        }
    }
    private async Task DiscoveryLoop(CancellationToken cancellationToken)
    {
        async Task BroadcastLoop()
        {
            using PeriodicTimer timer = new(TimeSpan.FromSeconds(30));
            do
            {
                DiscoveryMessage message = new()
                {
                    Protocol = ProtocolName,
                    Version = ProtocolVersion,
                    Type = "discover",
                    RequestId = Guid.NewGuid().ToString()
                };

                DeviceHandler(await DiscoveryBroadcaster.Broadcast(message, cancellationToken));

            } while (await timer.WaitForNextTickAsync(cancellationToken));
        }

        async Task ReceiveLoop()
        {
            // Continuously listen for incoming discovery requests.
            while (!cancellationToken.IsCancellationRequested)
            {
                DeviceHandler(await DiscoveryReceiver.Receive(cancellationToken));
            }
        }

        // Start listening before broadcasting.
        await Task.WhenAll(ReceiveLoop(), BroadcastLoop());
    }
    private void DeviceNotification(string hostName, Guid deviceId)
    {
        AppNotification? notification = new AppNotificationBuilder()
            .AddText($"{hostName} discovered")
            .AddText("Select an action:")
            .AddComboBox(new AppNotificationComboBox("action")
                .AddItem("open", "Open 2Screen")
                .AddItem("receive", "Receive display")
                .AddItem("cast", "Cast display")
                .SetSelectedItem("open"))
            .AddButton(new AppNotificationButton("Continue")
                .AddArgument("host", hostName)
                .AddArgument("deviceId", deviceId.ToString()))
            .BuildNotification();

        AppNotificationManager.Default.Show(notification);
    }
    private void DeviceHandler(IPEndPoint? remoteIpEndPoint)
    {
        if (remoteIpEndPoint is null || devices.Any(d => d.Address.Equals(remoteIpEndPoint.Address)))
        {
            return;
        }
        DiscoveredDevice device = new DiscoveredDevice
        {
            Name = Dns.GetHostEntry(remoteIpEndPoint.Address).HostName,
            Address = remoteIpEndPoint.Address,
            Id = Guid.NewGuid()
        };
        devices.Add(device);
        DeviceNotification(device.Name, device.Id);
    }
    private void OnNotificationInvoked(
    AppNotificationManager sender,
    AppNotificationActivatedEventArgs args)
    {
        string hostName = args.Arguments["host"];
        Guid deviceId = Guid.Parse(args.Arguments["deviceId"]);
        string action = args.UserInput["action"];
        DeviceAction deviceAction = action switch
        {
            "cast" => DeviceAction.Transmit,
            "receive" => DeviceAction.Receive,
            "open" => DeviceAction.None,
            _ => DeviceAction.None
        };
        if (deviceAction == DeviceAction.Transmit)
            ; // begin transmiting. futrre implemtnation
        if (deviceAction == DeviceAction.Receive)
            ; // begin receivinig. futrre implemtnation
        if (deviceAction == DeviceAction.None)
            ShowWindow();
    }
    private void ShowWindow()
    {
        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }
        Show();
        BringToFront();
    }

    private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
    {

    }
}
