using System.Net;
using System.Net.Sockets;
using TwoScreen.Core.Protocol;

namespace TwoScreen.Core.Networking;

public class DiscoveryBroadcaster
{
    public static async Task<IPEndPoint?> Broadcast(DiscoveryMessage message, CancellationToken cancellationToken)
    {
        try
        {
            using UdpClient udpClient = new UdpClient();
            udpClient.EnableBroadcast = true;
            udpClient.Client.ReceiveTimeout = 3000;

            IPEndPoint remoteIpEndPoint = new IPEndPoint(IPAddress.Broadcast, DiscoveryPort);

            byte[] transmitBytes = DiscoveryProtocol.Serialize(message);
            int bytesBroadcast = udpClient.Send(transmitBytes, transmitBytes.Length, remoteIpEndPoint);

            byte[] receiveBytes = udpClient.Receive(ref remoteIpEndPoint);
            DiscoveryMessage? returnData = DiscoveryProtocol.Parse(receiveBytes);

            if (returnData is null) return null;

            if (returnData.Type is not "response") return null;

            if (message.RequestId != returnData.RequestId) return null;

            DebugPrint("Protocol: " + returnData.Protocol);
            DebugPrint("Version: " + returnData.Version);
            DebugPrint("Type: " + returnData.Type);
            DebugPrint("Request ID: " + returnData.RequestId);
            DebugPrint("Sender: " + remoteIpEndPoint.Address.ToString() + ":" + remoteIpEndPoint.Port.ToString());

            return remoteIpEndPoint;
        }
        catch (SocketException e) when (e.SocketErrorCode == SocketError.TimedOut)
        {
            return null;
        }
    }
}
