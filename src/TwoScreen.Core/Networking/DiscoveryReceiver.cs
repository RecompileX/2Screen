namespace TwoScreen.Core.Networking;

using System.Net;
using System.Net.Sockets;
using System.Text;

public class DiscoveryReceiver
{
    public static void Receive()
    {
        try
        {
            using UdpClient udpClient = new UdpClient(DiscoveryPort);
            IPEndPoint remoteIpEndPoint = new IPEndPoint(IPAddress.Any, 0);

            byte[] receiveBytes = udpClient.Receive(ref remoteIpEndPoint);

            string returnData = Encoding.UTF8.GetString(receiveBytes);

            Console.WriteLine("Message: " + returnData);
            Console.WriteLine("Sender: " + remoteIpEndPoint.Address.ToString() + ":" + remoteIpEndPoint.Port.ToString());
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.ToString());
        }
    }
}
