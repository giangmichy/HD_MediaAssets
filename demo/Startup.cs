using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HD.Station.Startup
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = (IConfigurationRoot)configuration;
        }
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            if (Configuration["AppName"] == null || Configuration["AppName"].ToString() == "")
            {
                throw new System.Exception("Config AppName first");
            }

            services.AddHdMvc(Configuration)
                ;
            services.AddKendo();
        }

        public IConfigurationRoot Configuration;


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseStaticFiles();
            app.UseStatusCodePagesWithReExecute("/error/{0}");

            app.UseHdModules(env);

            //app.PrintRoutesAndEndpoints();
        }
    }

    [Feature(Required = true,
           Dependencies = new string[] {
               "DataProtection_DistributedCache",
            "HD_SqlLocalization",
            "Contents_Mvc", "Contents_SqlServer","WebComponents_Mediainfojs",
            "Contents_Dashboard","Contents_Notification", "Contents_Authorization",
            "Dashboard_SqlServer", "Dashboard_Mvc",
            "HumanResource_SqlServer",
            "Workflow_Invoker", "Workflow_DiagramContextFactory",
            "WebComponents_Upload_AssetStorage",
            "Metadata_SqlServer",
            "Security_SqlServer",
            "Security",
            "Security_Management","Security_SqlServer","Security","Security_Authorization","Security_Authorization_Permissions",
        "Security_Extensions_Group_Zone","Security_Extensions_Group_SqlServer","Security_Authentication","Security_Extensions_Group_Mvc",
        "Security_AccessRestriction","Security_Extensions_Notification","Security_Extensions_Group_ZoneSchedule","Security_AccessRestriction","Security_Extensions_Group",
        "Archive", "Archive_SqlServer",
        "Jobs_SqlServer"
       })]
    public class StartupDemo : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddResponseCaching();
        }
        public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IWebHostEnvironment env)
        {
            app.UseCors();
            app.UseResponseCaching();
        }
    }
}
