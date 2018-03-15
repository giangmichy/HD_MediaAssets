using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HD.Station.MediaAssets.Data;
using Microsoft.EntityFrameworkCore;
using HD.Data;

namespace HD.Station.MediaAssets.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMediaAssetData(this IServiceCollection services, IConfigurationRoot Configs)
        {
            services.AddDbContext<MediaAssetsDbContext>(options => options.UseSqlServer(Configs.GetConnectionString("MediaAsset")), ServiceLifetime.Transient);
            services.AddScoped<IDataContext, MediaAssetsDbContext>(provider => provider.GetRequiredService<MediaAssetsDbContext>());

            return services;
        }
    }
}
