using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Authorization
{
    public class DefaultContentSecurityBuilder : IContentSecurityBuilder
    {

        public IConfiguration Configuration => _configuration;
        //SecurityBuilder?.Configuration?.GetSection("ContentAuthorizationOptions");

        public IServiceCollection Services => _services;
        private readonly IConfiguration _configuration;
        private readonly IServiceCollection _services;

        public DefaultContentSecurityBuilder(IServiceCollection services, IConfiguration configuration)
        {
            _services = services;
            _configuration = configuration;
        }
    }
}
