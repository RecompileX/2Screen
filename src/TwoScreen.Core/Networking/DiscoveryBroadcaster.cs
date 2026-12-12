using System.Net;
using System.Net.Sockets;

namespace TwoScreen.Core.Networking;

public class DiscoveryBroadcaster
{
    public static int Broadcast(byte[] transmitBytes)
    {
        try
        {
            using UdpClient udpClient = new UdpClient();
            udpClient.EnableBroadcast = true;
            IPEndPoint endpoint = new IPEndPoint(IPAddress.Broadcast, DiscoveryPort);
            return udpClient.Send(transmitBytes, transmitBytes.Length, endpoint);
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.ToString());
            return -1;
        }
    }
}
