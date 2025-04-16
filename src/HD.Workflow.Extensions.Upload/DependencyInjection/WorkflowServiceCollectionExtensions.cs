using HD.Station.MediaAssets;
using HD.Station.Upload.Abstractions;
using HD.Station.WebComponents.Upload;
using HD.Workflow;
using HD.Workflow.Extensions;
using HD.Workflow.Extensions.Upload;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class WorkflowServiceCollectionExtensions
    {
        public static IServiceCollection AddWorkflowUploadProvider(this IServiceCollection services)
        {
            services.AddScoped<UploadProvider>();
            services.AddScoped<IActivityProvider, UploadProvider>(a => a.GetRequiredService<UploadProvider>());
            return services;
        }

        public static IUploadBuilder AddWorkflowDataProvider(this IUploadBuilder builder)
        {
            builder.Services.AddWorkflowUploadDataProvider(builder.Configuration.GetSection("WorkflowProviderOptions"));

            return builder;
        }

        public static IServiceCollection AddWorkflowUploadDataProvider(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<WorkflowProviderOptions>(configuration);

            services.AddScoped<IUploadDataProvider, UploadDataProvider>();
            services.AddScoped<IUploadNameGenerator, UploadNameGeneratorByAsset>();
            services.AddScoped<IUploadDirectoryGenerator, UploadDirectoryGeneratorByAsset>();
            
            services.AddScoped<UploadTypeProvider>();
            services.TryAddScoped<IUploadTypeProvider>(sp => sp.GetRequiredService<UploadTypeProvider>());
            services.AddScoped<IUploadTypeProvider<UploadType>>(sp => sp.GetRequiredService<UploadTypeProvider>());

            services.AddScoped<IAssetNameGenerator, AssetNameGenerator>();
            services.TryAddSingleton<MimeTypeService>();

            return services;
        }
    }
}
