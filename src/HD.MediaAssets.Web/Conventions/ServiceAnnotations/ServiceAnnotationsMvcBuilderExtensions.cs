using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.AspNetCore.Mvc.Conventions.ServiceAnnotations;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ServiceAnnotationsMvcBuilderExtensions
    {
        /// <summary>
        /// Registers annotations discovered services in the <see cref="IServiceCollection"/>.
        /// </summary>
        /// <param name="builder">The <see cref="IMvcBuilder"/>.</param>
        /// <returns>The <see cref="IMvcBuilder"/>.</returns>
        public static IMvcBuilder AddDiscoveryAnnotationServices(this IMvcBuilder builder)
        {
            var feature = new ServiceAnnotationsFeature();
            builder.PartManager.FeatureProviders.Add(new ServiceAnnotationsFeatureProvider());
            builder.PartManager.PopulateFeature(feature);

            foreach (var service in feature.Services)
            {
                // Don't add if service type and implement type already added
                if (builder.Services.Any(s => s.ServiceType == service.ServiceType && s.ImplementationType == service.ImplementationType))
                    continue;

                builder.Services.Add(service);
            }

            return builder;
        }
    }
}
