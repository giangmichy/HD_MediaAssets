using HD.AspNetCore.Mvc;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using HD.Station.MediaAssets.Services;
using HD.Workflow;
using Microsoft.Extensions.Logging;

namespace HD.MediaAssets.Web
{
    public class Startup
    {
        public Startup(IHostingEnvironment env)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(env.ContentRootPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);

            builder.AddEnvironmentVariables();
            Configuration = builder.Build();
        }

        public IConfigurationRoot Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddOptions();
            services.AddHdMvc(Configuration);
            services.AddWorkflow(Configuration);
            services.AddMediaAssetData(Configuration);

            services.AddKendo();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
        {
            loggerFactory.AddConsole();
            if (env.IsDevelopment())
            {
                //app.UseBrowserLink();
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
            }

            app.UseStaticFiles();
            app.UseDiscoveryEmbeddedStaticFiles();
            
            app.UseKendo(env);
            app.UseMvc(routes =>
            {
                routes.MapRoute(name: "default", template: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                routes.MapRoute(name: "areaEndsWithId", template: "{area:exists}/{controller=Users}/{action=Index}/{id?}");
                routes.MapRoute(name: "areaNonId", template: "{area:exists}/{controller=Home}/{action=Index}");
                routes.MapRoute(name: "home", template: "{controller=Home}/{action=Index}/{id?}");                
            });

            app.UseKendo(env);
        }
    }
}
