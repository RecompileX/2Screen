using System.ComponentModel;
using Microsoft.Windows.AppNotifications;
using TwoScreen.Core.Configuration;
using TwoScreen.Core.Devices;
using static TwoScreen.Core.Constants;


namespace TwoScreen.App;

public partial class MainForm : Form
{
    private readonly CancellationTokenSource cancellationTokenSource = new();
    private readonly BindingList<DiscoveredDevice> devices = new BindingList<DiscoveredDevice>();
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
}
