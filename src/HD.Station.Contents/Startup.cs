using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents
{
    [Feature(Dependencies = new string[] { "Workflow_SqlServer", "MediaAssets_SqlServer", "Notification" })]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddContentsFeature(configuration.GetSection("HD:Station:MediaAssets"))
                .AddContentThumbnailProvider()
                .AddManagers()
                .AddViewServices()
                .AddWorkflowCensorshipProviderNew()
                .UseSqlServer(configuration);
        }

        public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IWebHostEnvironment env)
        {
            routes.MapAreaControllerRoute("mam_route", "MAM", "MAM/{controller}/{action}", new { action = "Index", controller = "MAM" });
            routes.MapAreaControllerRoute("mam_route_alt", "MAM", "MAM/{controller}/{id:guid}/{action}");
        }
    }
}
