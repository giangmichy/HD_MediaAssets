using HD.Station.Dashboard.Mvc;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ViewServiceBuilderExtensions
    {
        public static IDashboardBuilder AddContentDashboardComponents(this IDashboardBuilder builder)
        {
            builder.Services.AddContentDashboardComponents();
            return builder;
        }

        public static IServiceCollection AddContentDashboardComponents(this IServiceCollection services)
        {
            services.AddDashboardComponent<ContentsOfUserDashboardComponent>();
            services.AddDashboardComponent<ContentReportDashboardComponent>();
            services.AddDashboardComponent<ApprovedContentsDashboardComponent>();
            services.AddDashboardComponent<ApprovedContentsReportDashboardComponent>();
            services.AddDashboardComponent<AssetDownloadDashboardComponent>();
            services.AddDashboardComponent<GeneralReportDashboardComponent>();
            services.AddDashboardComponent<GeneralProgrammeDashboardComponent>();
            services.AddDashboardComponent<MultiPlatformReportDashboardComponent>();
            return services;
        }
    }
}
