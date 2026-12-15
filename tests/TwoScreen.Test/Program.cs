namespace TwoScreen.Test;

using static TwoScreen.Core.Constants;
using TwoScreen.Core.Networking;
using TwoScreen.Core.Protocol;
using static System.Console;
using System.Net;

public partial class Program
{
    private static void Main()
    {
        int option = 0;
        IPEndPoint? remoteIpEndPoint = null;
        while (true)
        {
            option = 0;

            WriteLine("2Screen Discovery Test\n");

            WriteLine("1. Receive discovery packet");
            WriteLine("2. Broadcast discovery packet");
            WriteLine("0. Exit\n");

            Write("Select: ");

            if (!int.TryParse(ReadLine(), out option) || option is not (>= 0 and <= 2))
            {
                Error.WriteLine("\nInvalid Option.");
                continue;
            }
            Write('\n');
            break;
        }

        switch (option)
        {
            case 0:
                return;
            case 1:
                DiscoveryReceiver.Receive();
                break;
            case 2:
                DiscoveryMessage message = new DiscoveryMessage
                {
                    Protocol = ProtocolName,
                    Version = ProtocolVersion,
                    Type = "discover",
                    RequestId = Guid.NewGuid().ToString()
                };
                remoteIpEndPoint = DiscoveryBroadcaster.Broadcast(message);
                break;
        }
        if (remoteIpEndPoint is not null)
        {
            WriteLine("Connection successful.");
        }
    }
}
