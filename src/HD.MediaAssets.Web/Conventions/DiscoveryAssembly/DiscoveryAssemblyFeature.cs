using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace HD.AspNetCore.Mvc.Conventions.DiscoveryAssembly
{
    public class DiscoveryAssemblyFeature
    {
        public IList<Assembly> Assemblies { get; set; } = new List<Assembly>();
    }
}
