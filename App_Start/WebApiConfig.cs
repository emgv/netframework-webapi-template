using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NetFrameworkWebAPI.Application.Configurations;
using NetFrameworkWebAPI.Application.Services;
using NetFrameworkWebAPI.Controllers;
using NetFrameworkWebAPI.Filters;
using NetFrameworkWebAPI.Infrastructure;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Web.Http;
using ConfigurationBuilder = Microsoft.Extensions.Configuration.ConfigurationBuilder;
using ConfigurationManager = System.Configuration.ConfigurationManager;

namespace NetFrameworkWebAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            ConfigureDependenciInjection(config);

            // Custom filters
            config.Filters.Add(new HmacAuthenticationAttribute());

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            config.Formatters.Remove(config.Formatters.XmlFormatter);
        }

        private static void ConfigureDependenciInjection(HttpConfiguration config)
        {
            ConfigureLogging();

            var services = new ServiceCollection();

            services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.AddSerilog(dispose: true);
            });

            IConfiguration configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(GetAllConfigValues())
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            // Register DI services
            services.AddSingleton<AppConfig>();
            services.AddScoped<TestService>();

            // Don't forget to register controllers that need DI
            services.AddTransient<FooController>();

            var serviceProvider = services.BuildServiceProvider();
            config.DependencyResolver = new DefaultDependencyResolver(serviceProvider);
        }

        private static IEnumerable<KeyValuePair<string, string>> GetAllConfigValues()
        {
            var values = new List<KeyValuePair<string, string>>();

            foreach (string key in ConfigurationManager.AppSettings.AllKeys)
            {
                values.Add(new KeyValuePair<string, string>(key, ConfigurationManager.AppSettings[key]));
            }

            foreach (ConnectionStringSettings conn in ConfigurationManager.ConnectionStrings)
            {
                values.Add(new KeyValuePair<string, string>($"ConnectionStrings:{conn.Name}", conn.ConnectionString));
            }

            return values;
        }

        private static void ConfigureLogging()
        {
            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "logs", "log-.txt");

            Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(logPath,
                rollingInterval: RollingInterval.Day, // Creates a new file each day
                fileSizeLimitBytes: 100 * 1024 * 1024, // 100 MB
                rollOnFileSizeLimit: true,             // Start new file when 100MB hit
                retainedFileCountLimit: 10)            // Keep only the last 10 log files
            .CreateLogger();
        }
    }
}
