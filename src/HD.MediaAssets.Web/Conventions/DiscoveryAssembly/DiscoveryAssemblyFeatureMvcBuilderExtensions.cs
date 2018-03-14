using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.AspNetCore.Mvc.Conventions;
using HD.AspNetCore.Mvc.Conventions.DiscoveryAssembly;
using Microsoft.AspNetCore.Mvc.Razor.Compilation;
using Microsoft.Extensions.FileProviders;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class DiscoveryAssemblyMvcBuilderExtensions
    {
        /// <summary>
        /// Registers annotations discovered services in the <see cref="IServiceCollection"/>.
        /// </summary>
        /// <param name="builder">The <see cref="IMvcBuilder"/>.</param>
        /// <returns>The <see cref="IMvcBuilder"/>.</returns>
        public static IMvcBuilder AddDiscoveryAssemblyRazorView(this IMvcBuilder builder)
        {
            builder.PartManager.FeatureProviders.Add(new DiscoveryAssemblyFeatureProvider());
            var feature = new DiscoveryAssemblyFeature();
            builder.PartManager.PopulateFeature(feature);
            foreach (var assembly in feature.Assemblies)
            {
                builder.AddRazorOptions(options =>
                {
                    options.FileProviders.Add(new EmbeddedFileProvider(assembly));                    
                });                
            }
            
            return builder;
        }
    }
}
