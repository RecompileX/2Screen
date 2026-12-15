using System.Net;
using System.ComponentModel;

namespace TwoScreen.Core.Devices;

public enum DeviceAction
{
    None, Transmit, Receive
}

public class DiscoveredDevice
{
    public required string Name { get; init; }
    public required IPAddress Address { get; init; }
    public required Guid Id { get; init; }
    public DeviceAction Action { get; set; }
}
