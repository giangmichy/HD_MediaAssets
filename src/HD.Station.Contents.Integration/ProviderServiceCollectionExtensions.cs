using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Integration
{
    public static class ProviderServiceCollectionExtensions
    {
        public static IServiceCollection AddProviders(this IServiceCollection services)
        {
            services.AddScoped<IContentProvider, HDContentProvider>();
            return services;
        }
    }
}
