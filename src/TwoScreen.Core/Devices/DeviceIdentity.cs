using static System.IO.File;

namespace TwoScreen.Core.Configuration;

public class DeviceIdentity
{
    public class DeviceIdentity
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }

        public static DeviceIdentity LoadOrCreate()
        {
            if (File.Exists("config.json"){

            }
        }
    }
}
