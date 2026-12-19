using System.Net;
using System.Net.Sockets;
using TwoScreen.Core.Devices;
using TwoScreen.Core.Protocol;

namespace TwoScreen.Core.Networking;

public class DiscoveryBroadcaster
{
    public static async IAsyncEnumerable<DiscoveredDevice> Broadcast(CancellationToken cancellationToken)
    {
        using UdpClient udpClient = new UdpClient();
        udpClient.EnableBroadcast = true;

        IPEndPoint remoteIpEndPoint = new IPEndPoint(IPAddress.Broadcast, DiscoveryPort);

        DiscoveryMessage message = new DiscoveryMessage
        {
            Protocol = ProtocolName,
            Version = ProtocolVersion,
            Type = "discover",
            RequestId = Guid.NewGuid(),
            DeviceId = LocalIdentity.Id,
            Name = LocalIdentity.Name
        };

        byte[] transmitBytes = DiscoveryProtocol.Serialize(message);
        await udpClient.SendAsync(transmitBytes, remoteIpEndPoint, cancellationToken);

        while (!cancellationToken.IsCancellationRequested)
        {
            UdpReceiveResult result = await udpClient.ReceiveAsync(cancellationToken);

            byte[] receiveBytes = result.Buffer;
            remoteIpEndPoint = result.RemoteEndPoint;

            DiscoveryMessage? returnData = DiscoveryProtocol.Parse(receiveBytes);

            if (returnData is null)
                continue;

            if (returnData.Type is not "response")
                continue;

            if (message.RequestId != returnData.RequestId)
                continue;

            if (returnData.DeviceId == LocalIdentity.Id)
                continue;

            DebugPrint("Protocol: " + returnData.Protocol);
            DebugPrint("Version: " + returnData.Version);
            DebugPrint("Type: " + returnData.Type);
            DebugPrint("Request ID: " + returnData.RequestId);
            DebugPrint("Sender: " + remoteIpEndPoint.Address.ToString() + ":" + remoteIpEndPoint.Port.ToString());
            DebugPrint("Id: " + returnData.DeviceId.ToString());
            DebugPrint("Name: " + returnData.Name);

            yield return new DiscoveredDevice
            {
                Address = remoteIpEndPoint.Address,
                Id = returnData.DeviceId,
                Name = returnData.Name
            };
        }
    }
}
