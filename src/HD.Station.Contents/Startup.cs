using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
//using HD.Station.Upload.Services;
using HD.Station.Contents.Integration;
using Juice.Measurement;

namespace HD.Station.Contents
{
    [Feature(Dependencies = new string[] { "Workflow_SqlServer", "MediaAssets_SqlServer", "Notification" })]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.Configure<ContentOpenIdConnectOptions>(configuration.GetSection("HD:Station:Upload:OpenIdConnectOptions"));
            services.AddContentsFeature(configuration.GetSection("HD:Station:MediaAssets"))
                .AddContentThumbnailProvider()
                .AddManagers()
                .AddViewServices()
                .AddWorkflowCensorshipProviderNew()
                .UseSqlServer(configuration);

            if(!services.Any(x => x.ServiceType == typeof(ITimeTracker)))
            {
                services.AddExecutionTimeMeasurement();
            }
        }

        public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IWebHostEnvironment env)
        {
            routes.MapAreaControllerRoute("mam_route", "MAM", "MAM/{controller}/{action}/{id:guid}");
        }
    }
}
