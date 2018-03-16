using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HD.Station.Content.Data;
using Microsoft.EntityFrameworkCore;
using HD.Data;

namespace HD.Station.Content.Services
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddContentData(this IServiceCollection services, IConfigurationRoot Configs)
        {
            services.AddDbContext<MediaAssetsDbContext>(options => options.UseSqlServer(Configs.GetConnectionString("MediaAsset")), ServiceLifetime.Transient);
            services.AddScoped<IDataContext, MediaAssetsDbContext>(provider => provider.GetRequiredService<MediaAssetsDbContext>());

            return services;
        }
    }
}
