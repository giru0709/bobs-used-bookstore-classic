
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Bookstore.Web;
using System.Data.Entity;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;
using WebOptimizer;
using NLog.Extensions.Logging;

    namespace Bookstore
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add configuration sources
                builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                builder.Configuration.AddEnvironmentVariables();

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Configure client validation settings
                builder.Services.Configure<MvcOptions>(options =>
                {
                    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "The field is required.");
                });

                // Register filters
                builder.Services.AddMvc(options =>
                {
                    FilterConfig.RegisterGlobalFilters(options.Filters);
                });

                // Add bundling services
                builder.Services.AddWebOptimizer();

                // Add logging
                builder.Logging.ClearProviders();
                builder.Logging.AddConsole();
                builder.Logging.AddDebug();
                if (builder.Configuration["Services/LoggingService"] == "aws")
                {
                    // AWS logging can be added here
                }
                else if (builder.Configuration["Services/LoggingService"] == "local")
                {
                    builder.Logging.AddNLog();
                }

                // Configure Entity Framework
                var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");
                if (!string.IsNullOrEmpty(connectionString))
                {
// Register DbContext using EF6 (not EF Core)
                    builder.Services.AddScoped<DbContext>(provider =>
                    {
                        // Initialize your EF6 DbContext here
                        return null; // Replace with actual DbContext instantiation
                    });
                }

                // Register application services based on configuration
                ConfigureApplicationServices(builder.Services, builder.Configuration);

                //Added Services

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                // Use WebOptimizer (replacement for BundleConfig)
                app.UseWebOptimizer();

                //Added Middleware

                app.UseRouting();

                app.UseAuthorization();

                // Register routes
                app.UseEndpoints(endpoints =>
                {
                    // Register all areas
                    endpoints.MapControllerRoute(
                        name: "areas",
                        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                    // Default route
                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");

                    // Additional custom routes from RouteConfig
                    RouteConfig.RegisterRoutes(endpoints);
                });

                // Initialize bundles
                BundleConfig.RegisterBundles(app);

                app.Run();
            }

            private static void ConfigureApplicationServices(IServiceCollection services, IConfiguration configuration)
            {
                // Configure services based on environment settings
                var environment = configuration["Environment"] ?? "Development";

                // Authentication service configuration
                var authService = configuration["Services/Authentication"] ?? "local";
                if (authService == "aws")
                {
                    // Configure AWS Cognito authentication
                    services.AddAuthentication(options =>
                    {
                        // Configure authentication options
                    })
                    .AddOpenIdConnect(options =>
                    {
// Configure OpenID Connect options using Cognito settings
                        options.ClientId = configuration["Authentication/Cognito/LocalClientId"];
                        options.MetadataAddress = configuration["Authentication/Cognito/MetadataAddress"];
                        // Add other Cognito configuration
                    });
                }
                else if (authService == "local")
                {
                    // Configure local authentication
                    services.AddAuthentication(options =>
                    {
                        // Configure local authentication options
                    });
                }

                // File service configuration
                var fileService = configuration["Services/FileService"] ?? "local";
                if (fileService == "aws")
                {
                    // Configure AWS S3 file service
                    services.AddSingleton<IFileService>(provider =>
                    {
                        // Initialize AWS S3 file service
                        return null; // Replace with actual implementation
                    });
                }
                else if (fileService == "local")
                {
                    // Configure local file service
                    services.AddSingleton<IFileService>(provider =>
                    {
                        // Initialize local file service
                        return null; // Replace with actual implementation
                    });
                }

                // Image validation service
                var imageValidationService = configuration["Services/ImageValidationService"] ?? "local";
                if (imageValidationService == "local")
                {
                    // Configure local image validation
                    services.AddSingleton<IImageValidationService>(provider =>
                    {
                        // Initialize local image validation service
                        return null; // Replace with actual implementation
                    });
                }
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }

    // Extension classes to support migration from Global.asax.cs
    namespace Bookstore.Web
    {
        public static class FilterConfig
        {
            public static void RegisterGlobalFilters(FilterCollection filters)
            {
                // Migrate filter registration here
                filters.Add(new CustomHandleErrorAttribute());
            }
        }

        // Custom exception filter to replace HandleErrorAttribute
        public class CustomHandleErrorAttribute : IExceptionFilter
        {
            public void OnException(ExceptionContext context)
            {
                if (context.ExceptionHandled)
                    return;

                // Configure default error view
                var result = new ViewResult { ViewName = "Error" };

                // Add model state errors
                result.ViewData = new Microsoft.AspNetCore.Mvc.ViewFeatures.ViewDataDictionary(
                    new Microsoft.AspNetCore.Mvc.ModelBinding.EmptyModelMetadataProvider(),
                    new Microsoft.AspNetCore.Mvc.ModelBinding.ModelStateDictionary())
                {
                    Model = new HandleErrorInfo(context.Exception,
                        context.RouteData.Values["controller"]?.ToString() ?? string.Empty,
                        context.RouteData.Values["action"]?.ToString() ?? string.Empty)
                };

                context.Result = result;
                context.ExceptionHandled = true;
            }
        }

        // Helper class to maintain compatibility with old HandleErrorInfo
        public class HandleErrorInfo
        {
            public HandleErrorInfo(Exception exception, string controllerName, string actionName)
            {
                Exception = exception;
                ControllerName = controllerName;
                ActionName = actionName;
            }

            public Exception Exception { get; private set; }
            public string ControllerName { get; private set; }
            public string ActionName { get; private set; }
        }

        public static class RouteConfig
        {
            public static void RegisterRoutes(IEndpointRouteBuilder routes)
            {
                // Migrate custom routes here
            }
        }

        public static class BundleConfig
        {
            public static void RegisterBundles(WebApplication app)
            {
                // Migrate bundle configuration here
            }
        }

        // Placeholder interfaces for services
        public interface IFileService { }
        public interface IImageValidationService { }
    }