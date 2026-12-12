using System.Text.Json.Serialization;

namespace TwoScreen.Core.Protocol;

[JsonSerializable(typeof(DiscoveryMessage))]
internal partial class DiscoveryJsonContext : JsonSerializerContext
{
}
