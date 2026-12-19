namespace TwoScreen.Core.Networking;

using System.Net;
using System.Net.Sockets;
using TwoScreen.Core.Devices;
using TwoScreen.Core.Protocol;

public class DiscoveryReceiver
{
    public static async Task<DiscoveredDevice?> Receive(CancellationToken cancellationToken)
    {
        using UdpClient udpClient = new UdpClient(DiscoveryPort);

        UdpReceiveResult result = await udpClient.ReceiveAsync(cancellationToken);

        byte[] receiveBytes = result.Buffer;
        IPEndPoint remoteIpEndPoint = result.RemoteEndPoint;

        DiscoveryMessage? returnData = DiscoveryProtocol.Parse(receiveBytes);

        if (returnData is null) return null;

        if (returnData.Type is not "discover") return null;

        DebugPrint("Protocol: " + returnData.Protocol);
        DebugPrint("Version: " + returnData.Version);
        DebugPrint("Type: " + returnData.Type);
        DebugPrint("Request ID: " + returnData.RequestId);
        DebugPrint("Sender: " + remoteIpEndPoint.Address.ToString() + ":" + remoteIpEndPoint.Port.ToString());
        DebugPrint("Id: " + returnData.DeviceId.ToString());
        DebugPrint("Name: " + returnData.Name);

        DiscoveryMessage message = new DiscoveryMessage
        {
            Protocol = ProtocolName,
            Version = ProtocolVersion,
            Type = "response",
            RequestId = returnData.RequestId,
            DeviceId = LocalIdentity.Id,
            Name = LocalIdentity.Name
        };

        byte[] responseBytes = DiscoveryProtocol.Serialize(message);
        await udpClient.SendAsync(responseBytes, remoteIpEndPoint, cancellationToken);

        return new DiscoveredDevice
        {
            Address = remoteIpEndPoint.Address,
            Id = returnData.DeviceId,
            Name = returnData.Name
        };
    }
}
