using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Integration
{
    public static class ProviderServiceBuilderExtensions
    {
        public static IContentsFeatureBuilder AddProviders(this IContentsFeatureBuilder builder)
        {
            builder.Services.AddScoped<IContentProvider, HDContentProvider>();
            return builder;
        }
    }
}
