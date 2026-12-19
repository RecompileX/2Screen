using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.IO.File;

namespace TwoScreen.Core.Configuration;

public class DeviceIdentity
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }

    public static DeviceIdentity LoadOrCreate()
    {
        DeviceIdentity? identity;
        if (File.Exists("config.json"))
        {
            identity = JsonSerializer.Deserialize(ReadAllText("config.json"), ConfigJsonContext.Default.DeviceIdentity);
            if (identity is not null)
            {
                return identity;
            }
        }
        identity = new DeviceIdentity
        {
            Id = Guid.NewGuid(),
            Name = Dns.GetHostName()
        };
        File.WriteAllText("config.json", JsonSerializer.Serialize(identity, ConfigJsonContext.Default.DeviceIdentity));
        return identity;
    }
}

[JsonSerializable(typeof(DeviceIdentity))]
internal partial class ConfigJsonContext : JsonSerializerContext
{
}
