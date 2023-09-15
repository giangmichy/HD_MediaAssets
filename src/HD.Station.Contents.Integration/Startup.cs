using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HD.Station.Contents.Integration;
using HD.Station.Contents.Integration.EventHandler;

namespace HD.Station.Contents
{
    [Feature(Name = "Contents_Integration", Dependencies = new[] { "Contents", "Integration" })]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddProviders();
        }
    }
    [Feature(Name = "Contents_Integration_Noti", Dependencies = new[] { "Contents", "Integration" })]
    public class Startup2 : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddContentNotificationServives();
        }
        public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IWebHostEnvironment env)
        {

            app.RegisterNotificationEvent<ContentEvent>();
        }
    }
}
