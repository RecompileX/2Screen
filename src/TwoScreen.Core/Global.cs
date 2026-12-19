global using static TwoScreen.Core.Constants;
global using static TwoScreen.Core.Diagnostics;
global using static TwoScreen.Core.RuntimeConfig;
using TwoScreen.Core.Configuration;

namespace TwoScreen.Core;

public static class Constants
{
    public const int BroadcastInterval = 30000;
    public const int ProtocolVersion = 1;
    public const int MaxPacketSize = 512;
    public const int DiscoveryPort = 52020;
    public const int TCPPort = 52021;
    public const int StreamingPort = 52022;
    public const int DiscoveryTimeout = 3000;
    public const int DeviceExpiryInterval = 90000;
    public const int MaxDeviceNameLength = 64;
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

public static class RuntimeConfig
{
    public static readonly DeviceIdentity LocalIdentity = DeviceIdentity.LoadOrCreate();
}
