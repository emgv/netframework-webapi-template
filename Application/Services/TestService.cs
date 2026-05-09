using Microsoft.Extensions.Logging;
using NetFrameworkWebAPI.Application.Configurations;

namespace NetFrameworkWebAPI.Application.Services
{
    public class TestService
    {
        private readonly ILogger<TestService> _logger;
        private readonly AppConfig _appConfig;

        public TestService(AppConfig appConfig, ILogger<TestService> logger)
        {
            _appConfig = appConfig;
            _logger = logger;
        }

        public void Test()
        {
            _logger.LogInformation("TestService app-config {DummyConfig}", _appConfig.DummyConfig);
        }
    }
}