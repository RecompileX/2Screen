using System.Net;
using TwoScreen.Core.Devices;
using TwoScreen.Core.Protocol;
using TwoScreen.Core.Networking;
using static TwoScreen.Core.Constants;
using static TwoScreen.Core.RuntimeConfig;


namespace TwoScreen.App;

public partial class MainForm
{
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
        DeviceNotification(LocalIdentity);
    }
    private async Task DiscoveryLoop(CancellationToken cancellationToken)
    {
        async Task BroadcastLoop()
        {
            using PeriodicTimer timer = new(TimeSpan.FromSeconds(30));
            do
            {
                DiscoveryMessage message = new DiscoveryMessage
                {
                    Protocol = ProtocolName,
                    Version = ProtocolVersion,
                    Type = "discover",
                    RequestId = Guid.NewGuid(),
                    DeviceId = LocalIdentity.Id,
                    Name = LocalIdentity.Name
                };

                DeviceHandler(await DiscoveryBroadcaster.Broadcast(message, cancellationToken));

            } while (await timer.WaitForNextTickAsync(cancellationToken));
        }

        async Task ReceiveLoop()
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                DeviceHandler(await DiscoveryReceiver.Receive(cancellationToken));
            }
        }
        await Task.WhenAll(ReceiveLoop(), BroadcastLoop());
    }
}
