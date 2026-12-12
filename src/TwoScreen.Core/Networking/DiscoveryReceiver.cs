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

            byte[] receiveBytes = udpClient.Receive(ref remoteIpEndPoint);

            DiscoveryMessage? returnData = DiscoveryProtocol.Parse(receiveBytes);

            if (returnData is null) return;

            Console.WriteLine("Protocol: " + returnData.Protocol);
            Console.WriteLine("Version: " + returnData.Version);
            Console.WriteLine("Type: " + returnData.Type);
            Console.WriteLine("Request ID: " + returnData.RequestId);
            Console.WriteLine("Sender: " + remoteIpEndPoint.Address.ToString() + ":" + remoteIpEndPoint.Port.ToString());
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.ToString());
        }
    }
}
