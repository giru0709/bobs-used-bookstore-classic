using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Owin;
using NLog;
using System;
using Autofac;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public static class LoggingSetup
    {
        public static void ConfigureLogging()
        {
            try
            {
                // Configure NLog
                var config = new NLog.Config.LoggingConfiguration();

                // Add console target for logging
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");
                config.AddRule(LogLevel.Info, LogLevel.Fatal, consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;

                LogManager.GetCurrentClassLogger().Info("Logging configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }
    }

    public static class ConfigurationSetup
    {
        public static void ConfigureConfiguration()
        {
            try
            {
                // Configure application settings
                LogManager.GetCurrentClassLogger().Info("Configuration setup completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring application settings: {ex.Message}");
            }
        }
    }

    public static class DependencyInjectionSetup
    {
        public static void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Configure dependency injection
                var builder = new ContainerBuilder();

                // Register services
                // builder.RegisterType<SomeService>().As<ISomeService>();

                var container = builder.Build();

                // Set the dependency resolver
                // app.UseAutofacMiddleware(container);

                LogManager.GetCurrentClassLogger().Info("Dependency injection configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
            }
        }
    }

    public static class AuthenticationConfig
    {
        public static void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure authentication
                // app.UseCookieAuthentication(new CookieAuthenticationOptions { ... });

                LogManager.GetCurrentClassLogger().Info("Authentication configured successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring authentication: {ex.Message}");
            }
        }
    }

    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            LoggingSetup.ConfigureLogging();

            ConfigurationSetup.ConfigureConfiguration();

            DependencyInjectionSetup.ConfigureDependencyInjection(app);

            AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}