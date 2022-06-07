using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Authorization
{
    [Feature(Dependencies = new[] { "Contents", "Security" })]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddContentSecurity(configuration.GetSection("HD:Station:MediaAssets:ContentAuthorizationOptions"))
                .AddAuthorizationHandlers()
                .AddGroupAuthorizationHandlers()
                .AddWorkflowAuthorizationHandlers()
                .AddGroupContentAuthorization()
                .AddProgammeAuthorization();
        }
    }
}
