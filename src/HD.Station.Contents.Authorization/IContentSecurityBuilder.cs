using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Authorization
{
    public interface IContentSecurityBuilder
    {
        IConfiguration Configuration { get; }
        IServiceCollection Services { get; }
    }
}
