using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.AspNetCore.Mvc.Conventions.ServiceAnnotations
{
    public class ServiceAnnotationsFeature
    {
        public IServiceCollection Services { get; } = new ServiceCollection();
    }
}