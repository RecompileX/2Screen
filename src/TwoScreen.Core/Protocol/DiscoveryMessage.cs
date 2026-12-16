using System.Text.Json.Serialization;

namespace TwoScreen.Core.Protocol;

public class DiscoveryMessage
{
    [JsonPropertyName("protocol")]
    public required string Protocol { get; init; }

    [JsonPropertyName("type")]
    public required string Type { get; init; }

    [JsonPropertyName("request_id")]
    public required string RequestId { get; init; }

    [JsonPropertyName("version")]
    public required int Version { get; init; }

    [JsonPropertyName("device_id")]
    public required Guid DeviceId { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
