using Microsoft.AspNetCore.Mvc.ApplicationParts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyModel;
using System.IO;
using System.Reflection;

namespace HD.AspNetCore.Mvc.Conventions.DiscoveryAssembly
{
    public class DiscoveryAssemblyFeatureProvider : IApplicationFeatureProvider<DiscoveryAssemblyFeature>
    {

        private const string AssemblyNamePrefix = "HD.";

        public void PopulateFeature(IEnumerable<ApplicationPart> parts, DiscoveryAssemblyFeature feature)
        {

            foreach (var assembly in parts.OfType<AssemblyPart>().Select(p => p.Assembly))
            {
                if (assembly.GetName().Name.StartsWith(AssemblyNamePrefix) && !feature.Assemblies.Contains(assembly))
                {
                    feature.Assemblies.Add(assembly);
                }
            }
           
        }
        
        
    }
}
