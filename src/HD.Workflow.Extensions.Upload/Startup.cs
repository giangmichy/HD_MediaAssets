using HD.Station;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Workflow.Extensions.Upload
{
    [Feature(Name = "WebComponents_Upload_AssetStorage", Dependencies = new string[] { "WebComponents_Upload" })]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddWorkflowUploadProvider()
                .AddWorkflowUploadDataProvider(configuration.GetSection("HD:Station:Upload:WorkflowProviderOptions"));
        }
    }
}
