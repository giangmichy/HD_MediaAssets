using HD.Station.Infrastructure.ApplicationParts;
using HD.Station.Infrastructure.Conventions;
using HD.Station.WebComponents;
using HD.Station.MediaAssets.Services;
using HD.TVAD.Web.Infrastructure;
using HD.Workflow;
using HD.Workflow.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Serialization;
using Microsoft.AspNetCore.DataProtection;
using HD.TVAD.Infrastructure.DataProtections;
using HD.TVAD.Entities.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using HD.TVAD.ApplicationCore.Repositories;
using HD.TVAD.Infrastructure.Repositories;

namespace HD.TVAD.Web
{
	public class Startup
	{
		public Startup(IHostingEnvironment env)
		{
			var builder = new ConfigurationBuilder()
				.SetBasePath(env.ContentRootPath)
				.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
				.AddJsonFile($"appsettings.{env.EnvironmentName}.json", optional: true);

			if (env.IsDevelopment())
			{
				// For more details on using the user secret store see https://go.microsoft.com/fwlink/?LinkID=532709
				builder.AddUserSecrets<Startup>();
			}

			builder.AddEnvironmentVariables();
			Configuration = builder.Build();
		}

		public IConfigurationRoot Configuration { get; }

		// This method gets called by the runtime. Use this method to add services to the container.
		public void ConfigureServices(IServiceCollection services)
		{
			// Register the IConfiguration instance which MyOptions binds against.
			services.Configure<Settings>(Configuration);
			services.AddDbContexts(Configuration);
			services.RegisterRepositories();            
            //	services.AddDataProtection(Configuration.GetSection("DataProtection").Get<HD.TVAD.Infrastructure.DataProtections.DataProtectionOptions>())
            //	.SetApplicationName(Configuration["AppName"] ?? "HD.TVAd");

            services.IdentityConfigureServices();

			services.AddCacheServices(Configuration);
			services.AddMemoryCache();

            services.AddSession(s =>
            {
                s.CookieName = Configuration["AppName"] ?? "HD.TVAd";
            });

            services.Configure<FormOptions>(x =>
			{
				x.ValueLengthLimit = int.MaxValue;
				x.MultipartBodyLengthLimit = int.MaxValue;
				x.MultipartHeadersLengthLimit = int.MaxValue;
			});

			services.AddMvc(options =>
			{
				options.Conventions.Add(new AsyncActionConvention());

			})
			.AddJsonOptions(
				options =>
				{
					options.SerializerSettings.ContractResolver = new DefaultContractResolver();
				}
				)
			.AddFeatureViewLayout()
			.ConfigureApplicationPartManager(manager =>
			{
				manager.FeatureProviders.Add(new DiscoveryServiceFeatureProvider());
			})
			.AddDiscoveredServices()
			.AddDataAnnotationsLocalization()
			.AddViewLocalization();

			services.AddKendo();

			// Add workflow services  

		//	services.AddWorkflow(Configuration);
			services.AddWorkflowMvc(Configuration);
			services.AddWorkflowContentExtension(Configuration);
		//	services.AddDynamicFieldset(Configuration);
			services.AddWorkflowManagement(Configuration);
			services.AddUploadHandler(Configuration);
			services.AddWorkflowUploadExtension(Configuration);
		//	services.AddAssetUploadExtension(Configuration);
			services.AddMediaAssetService(Configuration);
			services.AddUploadFileNameGeneratorByAsset(Configuration);

            // Add application services.
            services.AddSingleton<Localization.Repositories.CultureProvider>();
			services.AddSingleton<IStringLocalizerFactory, Localization.Repositories.SqlStringLocalizerFactory>();
			services.AddLocalization();
		}

		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory)
		{
			loggerFactory.AddConsole(Configuration.GetSection("Logging"));
			loggerFactory.AddDebug();

			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
				app.UseDatabaseErrorPage();
				//  app.UseBrowserLink();
			}
			else
			{
				app.UseExceptionHandler("/Home/Error");
			}

			var services = app.ApplicationServices;
			var cultures = services.GetRequiredService<Localization.Repositories.CultureProvider>().GetSupportedCultureInfoAsync().Result;
			app.UseRequestLocalization(new RequestLocalizationOptions
			{
				DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en-US"),
				FallBackToParentCultures = true,
				FallBackToParentUICultures = true,
				SupportedCultures = cultures,
				SupportedUICultures = cultures
			});

			app.UseStaticFiles();
			//		app.UseIdentity();
			app.UseAuthentication();
			app.UseSession();
		//	app.UseWorkflowMvcStaticFiles();
		//	app.UseWorkflowManagementStaticFiles();

		//	app.UseMediainfojsStaticFiles();
		//	app.UseUploadStaticFiles();
	//		app.UseUploadMiddleware();
		//	app.UseAssetUploadStaticFiles();
	//		app.UseWorkflowApiMiddleware();
			app.UseMvc(routes =>
			{
				routes.MapRoute(
					 name: "areaDefault",
					 template: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
				 );

				routes.MapRoute(
					name: "default",
					template: "{controller=Home}/{action=Index}/{id?}"
				);

				routes.MapRoute(
					name: "toolsApiRoute",
					template: "api/tools/{controller}/{action}/{id?}"
				);

				routes.MapRoute(
					name: "homeApiRoute",
					template: "api/home/{controller}/{action}/{id?}"
				);

				routes.MapRoute(
					name: "managersApiRoute",
					template: "api/managers/{controller}/{action}/{id?}"
				);
			});
			app.UseKendo(env);		

		}
	}
}