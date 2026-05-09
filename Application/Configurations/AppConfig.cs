using Microsoft.Extensions.Configuration;

namespace NetFrameworkWebAPI.Application.Configurations
{
    public class AppConfig
    {
        public string HMACKey { get; }
        public string DummyConfig { get; }

        public AppConfig(IConfiguration config)
        {
            HMACKey = config["HMACKey"];
            DummyConfig = config["DummyConfig"];
        }
    }
}