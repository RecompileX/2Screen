global using static TwoScreen.Core.Constants;
global using static TwoScreen.Core.Diagnostics;

namespace TwoScreen.Core;

public static class Constants
{
    public const int BroadcastInterval = 30000;
    public const int ProtocolVersion = 1;
    public const int MaxPacketSize = 512;
    public const int DiscoveryPort = 52020;
    public const int ConnectionPort = 52021;
    public const string ProtocolName = "2Screen";
}

public static class Diagnostics
{
    public const bool DebugEnabled = true;
    public static void DebugPrint(string message)
    {
        if (DebugEnabled) Console.Error.WriteLine(message);
    }
}
