using HD.Localization;
using HD.Localization.Repositories;
using HD.Station.Infrastructure.ApplicationParts;
using HD.Station.Infrastructure.Conventions;
using HD.MediaAssets.ApplicationCore.Data;
using HD.MediaAssets.ApplicationCore.Identity;
using HD.MediaAssets.Web.Infrastructure;
using HD.MediaAssets.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System;
using HD.WebComponents;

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
            services.Configure<ConfigClass>(Configuration);

            // Add framework services.
            services.AddDbContext<HDAdDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            services.AddContentMetadata(Configuration);
            services.AddDbContext<LocalizationDbContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("LocalizationConnection")));

            services.AddDbContext<HD.MediaAssets.Entities.Context.TVAdContext>(options =>
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));

            HD.MediaAssets.Entities.Repositories.RepositoryExtensions.RegisterRepositories(services);

            services.AddScoped<IDataContext, HDAdDbContext>( service => service.GetRequiredService<HDAdDbContext>());

			services.AddScoped<IPasswordHasher<HD.MediaAssets.Entities.Entities.Security.User>, HD.MediaAssets.Processing.Identity.PasswordHasher<HD.MediaAssets.Entities.Entities.Security.User>>();
            services.AddScoped<IUserPasswordStore<HD.MediaAssets.Entities.Entities.Security.User>, HD.MediaAssets.Processing.Identity.UserStore<HD.MediaAssets.Entities.Entities.Security.User>>();
            services.AddScoped<IUserRoleStore<HD.MediaAssets.Entities.Entities.Security.User>, HD.MediaAssets.Processing.Identity.UserStore<HD.MediaAssets.Entities.Entities.Security.User>>();

			services.AddScoped<IAuthorizationTvadService, AuthorizationTvadService>();
			services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
            
			services.AddIdentity<HD.MediaAssets.Entities.Entities.Security.User, HD.MediaAssets.Entities.Entities.Security.Permission>()
                .AddUserStore<HD.MediaAssets.Processing.Identity.UserStore<HD.MediaAssets.Entities.Entities.Security.User>>()
                .AddRoleStore<HD.MediaAssets.Processing.Identity.RoleStore<HD.MediaAssets.Entities.Entities.Security.Permission>>()
				.AddDefaultTokenProviders();

			services.Configure<IdentityOptions>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequiredLength = 6;
				options.Password.RequireLowercase = false;
				options.Password.RequireNonAlphanumeric = false;
				options.Password.RequireUppercase = false;

				options.Lockout.MaxFailedAccessAttempts = 10;
				options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);

				options.Cookies.ApplicationCookie.ExpireTimeSpan = TimeSpan.FromDays(150);
				options.Cookies.ApplicationCookie.LoginPath = "/Home/Auth/LogIn";
				options.Cookies.ApplicationCookie.LogoutPath = "/Account/LogOff";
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
            //	.AddServiceAnnotationsFeature()

            .AddFeatureViewLayout()
            //	.AddJsonOptions(options => options.SerializerSettings.ContractResolver = new DefaultContractResolver());
            .ConfigureApplicationPartManager(manager =>
            {
                manager.FeatureProviders.Add(new DiscoveryServiceFeatureProvider());
            })
            .AddDiscoveredServices()
            .AddDataAnnotationsLocalization()
            .AddViewLocalization();

			services.AddKendo();
			
			// Add Tvad services			

			services.AddRepositories();
			services.AddServices();
			// Add application services.

			services.AddTransient<IEmailSender, AuthMessageSender>();
            services.AddTransient<ISmsSender, AuthMessageSender>();

            services.AddSingleton<HD.Localization.Repositories.CultureProvider>();
            services.AddSingleton<IStringLocalizerFactory, HD.Localization.Repositories.SqlStringLocalizerFactory>();
            services.AddLocalization();

            services.AddDistributedMemoryCache();

            services.AddMemoryCache()
                .AddSession(s =>
                {
                    s.CookieName = "HDTVAD";
                });

            //Bootstrapper.Initital();
		}

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env, ILoggerFactory loggerFactory, HDAdDbContext context, HD.MediaAssets.Entities.Context.TVAdContext tvadContext)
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
            var cultures = services.GetRequiredService<HD.Localization.Repositories.CultureProvider>().GetSupportedCultureInfoAsync().Result;
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en-US"),
                FallBackToParentCultures = true,
                FallBackToParentUICultures = true,
                SupportedCultures = cultures,
                SupportedUICultures = cultures
            });

            app.UseStaticFiles();
			
			app.UseIdentity();

            app.UseSession();

            // Add external authentication middleware below. To configure them please see https://go.microsoft.com/fwlink/?LinkID=532715

            app.UseMvc(routes =>
			{
				routes.MapAreaRoute(
					name: "ContentDefaultRoute",
					areaName: "Content",
					template: "Content/{controller}/{action=Index}/{id?}"

                );
				routes.MapAreaRoute(
					name: "AccountingDefaultRoute",
					areaName: "Accounting",
					template: "Accounting/{controller}/{action=Index}/{id?}"

				);
				routes.MapAreaRoute(
					name: "AssetApproveRoute",
					areaName: "Manager",
					template: "Manager/Asset/Approve/{id?}"

				);
				routes.MapAreaRoute(
					name: "BookingRoute",
					areaName: "Booking",
					template: "Booking/{controller}/{action=Index}/{id?}"

				);
				routes.MapAreaRoute(
					name: "ReportRoute",
					areaName: "Report",
					template: "Report/{controller}/{action=Index}/{id?}"

				);

                routes.MapAreaRoute(
                    name: "ToolsRoute",
                    areaName: "Tools",
                    template: "Tools/{controller=Translator}/{action=Index}/{id?}"

                );

                routes.MapAreaRoute(
                    name: "HomeRoute",
                    areaName: "Home",
                    template: "Home/{controller}/{action=Index}/{id?}"

                );

                routes.MapRoute(
                    name: "toolsApiRoute",
                    template: "api/tools/{controller}/{action}/{id?}"
                );

                routes.MapRoute(
                    name: "homeApiRoute",
                    template: "api/home/{controller}/{action}/{id?}"
                );

                routes.MapAreaRoute(
                    name: "ManagersRoute",
                    areaName: "Managers",
                    template: "Managers/{controller}/{action=Index}/{id?}"

                );

                routes.MapRoute(
                    name: "managersApiRoute",
                    template: "api/managers/{controller}/{action}/{id?}"
                );

                routes.MapAreaRoute(
                    name: "ReportsRoute",
                    areaName: "Reports",
                    template: "Reports/{controller}/{action=Index}/{id?}"

                );

                routes.MapRoute(
                    name: "default",
                    template: "{controller=Home}/{action=Index}/{id?}");

			});

			app.UseKendo(env);

            context.Database.EnsureCreated();
           

            StartData.UserPermissionExtensions.RegisterAll(tvadContext);

            StartData.AccessZoneEnumExtentions.RegisterAll(tvadContext);

            StartData.UriTypeEnumExtentions.RegisterAll(tvadContext);

            StartData.FileTypeEnumExtentions.RegisterAll(tvadContext);

            StartData.StorageExtentions.Register(tvadContext);
        }
    }
}