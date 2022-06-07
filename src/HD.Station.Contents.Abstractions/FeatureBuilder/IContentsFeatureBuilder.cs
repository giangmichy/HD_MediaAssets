using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents
{
    public interface IContentsFeatureBuilder
    {
        IServiceCollection Services { get; }
        IConfiguration Configuration { get; }
    }
}
