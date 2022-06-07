using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Notification
{
    [Feature(Dependencies = new[] { "Contents", "Notification" })]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddContentNotificationServives()
                .AddWorkflowNotificationServices()
                ;
        }
    }
}
