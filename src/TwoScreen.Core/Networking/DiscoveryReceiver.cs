namespace TwoScreen.Core.Networking;

using System.Net;
using System.Net.Sockets;
using TwoScreen.Core.Protocol;

public class DiscoveryReceiver
{
    public static void Receive()
    {
        try
        {
            using UdpClient udpClient = new UdpClient(DiscoveryPort);
            IPEndPoint remoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);
            udpClient.Client.ReceiveTimeout = 30000;

            byte[] receiveBytes = udpClient.Receive(ref remoteIpEndPoint);

            DiscoveryMessage? returnData = DiscoveryProtocol.Parse(receiveBytes);

            if (returnData is null) return;

            if (returnData.Type is not "discover") return;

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
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.ToString());
        }
    }
}
