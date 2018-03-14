using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Configuration;
using HD.AspNetCore.Mvc;
using HD.AspNetCore.Mvc.Conventions.DiscoveryAssembly;
using System.Reflection;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class DiscoveryAssemblyAppBuilderExtensions
    {
        public static IApplicationBuilder UseDiscoveryEmbeddedStaticFiles(this IApplicationBuilder app)
        {
            var feature = new DiscoveryAssemblyFeature();
            var appPartManager = app.ApplicationServices.GetService<Microsoft.AspNetCore.Mvc.ApplicationParts.ApplicationPartManager>();
            appPartManager.PopulateFeature(feature);

            foreach (var assembly in feature.Assemblies)
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new EmbeddedFileProvider(
                        assembly,
                        assembly.GetName().Name + ".wwwroot"
                    ),
                });

                var locations = assembly.GetManifestResourceNames().Where(s => s.Contains(".www.")).Select(s => s.Substring(0, s.IndexOf(".www.") + 4)).Distinct();
                foreach (var loc in locations)
                {
                    app.UseStaticFiles(new StaticFileOptions
                    {
                        FileProvider = new EmbeddedFileProvider(
                            assembly, loc
                        )
                    });
                }
            }


            // Static file for Feature Folder Layout
            var provider = app.ApplicationServices.GetService<IActionDescriptorCollectionProvider>();
            var controller = provider.ActionDescriptors.Items
                .OfType<ControllerActionDescriptor>()
                .Select(a => new { Controller = a.ControllerName, Area = a.GetAreaName() }).Distinct();

            var paths = controller.SelectMany(c => {
                if (string.IsNullOrWhiteSpace(c.Area))
                {
                    return new string[] { $"Features/{c.Controller}/www" };
                } else
                {
                    return new string[] { $"Features/{c.Area}/{c.Controller}/www", $"Features/{c.Area}/www" };
                }
            });

            foreach (var p in paths.Distinct())
            {
                var dir = Path.GetFullPath(p);
                if (Directory.Exists(dir))
                {
                    app.UseStaticFiles(new StaticFileOptions
                    {
                        FileProvider = new PhysicalFileProvider(dir)
                    });
                }
            }

            return app;
        }
    }
}
