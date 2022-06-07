using HD.Station.Contents;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ContentsServiceCollectionExtensions
    {
        public static IContentsFeatureBuilder AddContentsFeature(this IServiceCollection services, IConfiguration configuration)
        {
            //services.Configure<ContentsSettings>(configuationRoot); // need to remove
            services.Configure<ContentOptions>(configuration);
            return new DefaultContentsFeatureBuilder(services, configuration);
        }
    }
}
