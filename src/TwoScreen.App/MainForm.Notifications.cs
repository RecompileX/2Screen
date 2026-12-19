using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using TwoScreen.Core.Configuration;
using TwoScreen.Core.Devices;

namespace TwoScreen.App;

public partial class MainForm
{
    private void DeviceNotification(DeviceIdentity deviceIdentity)
    {
        AppNotification? notification = new AppNotificationBuilder()
            .AddText($"{deviceIdentity.Name} discovered")
            .AddText("Select an action:")
            .AddComboBox(new AppNotificationComboBox("action")
                .AddItem("open", "Open 2Screen")
                .AddItem("receive", "Receive display")
                .AddItem("cast", "Cast display")
                .SetSelectedItem("open"))
            .AddButton(new AppNotificationButton("Continue")
                .AddArgument("host", deviceIdentity.Name)
                .AddArgument("deviceId", deviceIdentity.Id.ToString()))
            .BuildNotification();

        AppNotificationManager.Default.Show(notification);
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
            ; // begin transmiting. future implemtnation
        if (deviceAction == DeviceAction.Receive)
            ; // begin receivinig. future implemtnation
        if (deviceAction == DeviceAction.None)
        {
            ShowWindow();
        }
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
}
