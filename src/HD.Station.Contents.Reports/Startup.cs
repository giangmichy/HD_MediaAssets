using HD.Station.Reports.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Reports
{
    [Feature(Name = "Content_Reports")]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddScoped<IReportSource, ContentDatatableSource>();
            services.AddScoped<IReportSource, UserLogReportDatatableSource>();
            services.AddScoped<IReportSource, ContentRunLogReportDatatableSource>();
        }
    }
}
