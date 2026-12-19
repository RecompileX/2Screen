using System.Text.Json;

namespace TwoScreen.Core.Protocol;

public static class DiscoveryProtocol
{
    public static byte[] Serialize(DiscoveryMessage message) => JsonSerializer.SerializeToUtf8Bytes(message, DiscoveryJsonContext.Default.DiscoveryMessage);
    public static DiscoveryMessage? Parse(byte[] message)
    {
        if (message.Length is 0 or > MaxPacketSize) return null;
        DiscoveryMessage? parsedMessage;
        try
        {
            parsedMessage = JsonSerializer.Deserialize(message, DiscoveryJsonContext.Default.DiscoveryMessage);
        }
        catch (JsonException e)
        {
            DebugPrint(e.ToString());
            return null;
        }

        if (parsedMessage is null) return null;

        if (parsedMessage.Protocol is not ProtocolName) return null;

        if (parsedMessage.RequestId == Guid.Empty) return null;

        if (parsedMessage.Version is not ProtocolVersion) return null;

        if (parsedMessage.Type is not ("discover" or "response")) return null;

        if (parsedMessage.DeviceId == Guid.Empty) return null;

        if(string.IsNullOrWhiteSpace(parsedMessage.Name)) return null;

        return parsedMessage;
    }
}
