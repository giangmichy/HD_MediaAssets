using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents
{
    public class DefaultContentsFeatureBuilder:IContentsFeatureBuilder
    {
        public IServiceCollection Services { get; set; }
        public IConfiguration Configuration { get; set; }

        public DefaultContentsFeatureBuilder(IServiceCollection services, IConfiguration configuration)
        {
            Services = services;
            Configuration = configuration;
        }
    }
}
