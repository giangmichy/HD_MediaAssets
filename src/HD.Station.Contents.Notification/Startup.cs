using HD.Station.Notification;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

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

            services.TryAddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();
        }
    }

    [Feature(Name = "Contents_Notification_V2", Dependencies = new[] { "Contents", "Notification" })]
    public class Startup2 : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddContentNotificationServives_V2()
                .AddWorkflowNotificationServices()
                ;
            services.TryAddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();
        }
    }
}
