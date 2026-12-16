namespace TwoScreen.Core.Networking;

using System.Net;
using System.Net.Sockets;
using TwoScreen.Core.Protocol;

public class DiscoveryReceiver
{
    public static async Task<IPEndPoint?> Receive(CancellationToken cancellationToken)
    {
        try
        {
            using UdpClient udpClient = new UdpClient(DiscoveryPort);
            IPEndPoint remoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);
            udpClient.Client.ReceiveTimeout = -1;

            byte[] receiveBytes = udpClient.Receive(ref remoteIpEndPoint);

            DiscoveryMessage? returnData = DiscoveryProtocol.Parse(receiveBytes);

            if (returnData is null) return null;

            if (returnData.Type is not "discover") return null;

            DebugPrint("Protocol: " + returnData.Protocol);
            DebugPrint("Version: " + returnData.Version);
            DebugPrint("Type: " + returnData.Type);
            DebugPrint("Request ID: " + returnData.RequestId);
            DebugPrint("Sender: " + remoteIpEndPoint.Address.ToString() + ":" + remoteIpEndPoint.Port.ToString());

            DiscoveryMessage message = new DiscoveryMessage
            {
                Protocol = ProtocolName,
                Version = ProtocolVersion,
                Type = "response",
                RequestId = returnData.RequestId
            };

            byte[] responseBytes = DiscoveryProtocol.Serialize(message);
            udpClient.Send(responseBytes, responseBytes.Length, remoteIpEndPoint);

            return remoteIpEndPoint;
        }
        catch (SocketException e) when (e.SocketErrorCode == SocketError.TimedOut)
        {
            return null;
        }
    }
}
