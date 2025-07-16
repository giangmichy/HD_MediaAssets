using HD.AspNetCore.Mvc;
using HD.Station.Security.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authentication;
using System.IdentityModel.Tokens.Jwt;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using System.Net.NetworkInformation;

namespace HD.Station.Startup
{
    [Feature(Required = true)]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {

            services.AddOptions<ForwardedHeadersOptions>()
                .Configure(options =>
                {
                    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

                    // Only loopback proxies are allowed by default. Clear that restriction because forwarders are
                    // being enabled by explicit configuration.
                    options.KnownNetworks.Clear();
                    options.KnownProxies.Clear();
                    options.KnownProxies.Add(System.Net.IPAddress.Parse("127.0.0.1"));
                })
                .Bind(configuration.GetSection("ForwardedHeadersOptions"))
                .Configure(options =>
                {
                    var knownProxies = configuration.GetSection("ForwardedHeadersOptions:KnownProxies").Get<string[]>();

                    foreach (var address in knownProxies ?? Array.Empty<string>())
                    {
                        options.KnownProxies.Add(System.Net.IPAddress.Parse(address));
                    }
                });

            JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

            //var appName = configuration["AppName"] ?? configuration["App:Name"] ?? Assembly.GetAssembly(typeof(Startup))?.FullName?.Replace(".", "-") ?? "HDStation";
            var appName = configuration["AppName"] ?? configuration["App:Name"] ?? Assembly.GetAssembly(typeof(Startup))?.FullName ?? "HD.Station.Oidc";


            //services.AddAuthentication(options =>
            //{
            //    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            //    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            //    options.DefaultForbidScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            //})
            //    .AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
            //    {
            //        options.Cookie.Name = appName;
            //    })
            //    .AddOpenIdConnect(options =>
            //    {
            //        options.Authority = configuration.GetSection("OpenIdConnect:Authority").Get<string>();
            //        //	"https://iisnet6-identity.hdstation.net";

            //        options.ClientId = configuration.GetSection("OpenIdConnect:ClientId").Get<string>();
            //        options.ClientSecret = configuration.GetSection("OpenIdConnect:ClientSecret").Get<string>();

            //        options.ResponseType = "code";

            //        options.Scope.Clear();
            //        options.Scope.Add("openid");
            //        options.Scope.Add("profile");

            //        options.ClaimActions.MapJsonKey("email_verified", "email_verified");

            //        options.SaveTokens = true;
            //        options.GetClaimsFromUserInfoEndpoint = true;

            //        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
            //        {
            //            NameClaimType = "name",
            //            RoleClaimType = "role"
            //        };

            //        options.Events = new OpenIdConnectEvents
            //        {
            //            OnRedirectToIdentityProviderForSignOut = OnRedirectToIdentityProviderForSignOutAsync,
            //            OnAccessDenied = context =>
            //            {
            //                context.Response.Redirect("/Account/Auth/AccessDenied");
            //                return context.Response.CompleteAsync();
            //            },
            //            OnRemoteFailure = context =>
            //            {
            //                context.Response.Redirect("/Account/Auth/AccessDenied");
            //                return context.Response.CompleteAsync();
            //            }
            //        };

            //        options.AccessDeniedPath = "/Account/Auth/AccessDenied";
            //    });

            services.ConfigureExternalCookie(options =>
            {
                options.AccessDeniedPath = "/Account/Auth/AccessDenied";
            });
            services.AddWorkflowBackgroundProvider(configuration);

            #region HD.Station.Security.Authentication services
            var themeServiceDescriptor = new ServiceDescriptor(typeof(IThemeManager), typeof(IdentityThemeManager), ServiceLifetime.Scoped);
            services.Replace(themeServiceDescriptor);

            services.AddScoped<ThemeClaimsManager>();

            services.Configure<SecurityStampValidatorOptions>(config =>
            {
                config.ValidationInterval = TimeSpan.FromSeconds(100);
            });

            services.TryAdd(new ServiceDescriptor(typeof(IMenuFactory), typeof(DefaultMenuFactory), ServiceLifetime.Scoped));

            #endregion

            services.AddKendo();

            services.AddResponseCaching();
            services.Configure<IISServerOptions>(options =>
            {
                options.AllowSynchronousIO = true;
            });

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(typeof(Startup).Assembly));

            AddDistributedCache(services, configuration, appName);
            services.AddDataProtection().PersistKeysToDistributedCache();

            services.AddSession(s =>
            {
                s.Cookie.HttpOnly = true;
                s.Cookie.IsEssential = true;
                s.Cookie.Name = appName;
                configuration.GetSection("SessionOptions").Bind(s);
            });
        }
        private async Task OnRedirectToIdentityProviderForSignOutAsync(RedirectContext context)
        {
            context.ProtocolMessage.IdTokenHint = await context.HttpContext.GetTokenAsync(OpenIdConnectDefaults.AuthenticationScheme, "id_token");
        }

        public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IWebHostEnvironment env)
        {
            app.UseCors();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();
            app.UseResponseCaching();

            routes.MapGet("/id_token", async (context) =>
            {
                await context.Response.WriteAsync((await context.GetTokenAsync(OpenIdConnectDefaults.AuthenticationScheme, "id_token")) ?? "xxx");
            });
        }

        private void AddDistributedCache(IServiceCollection services, IConfigurationRoot configuration, string appName)
        {
            var options = configuration.GetSection("DistributedCache").Get<DistributedCacheOption>();

            if (options.Provider == DistributedCacheProvider.Redis)
            {
                services.AddStackExchangeRedisCache(opts =>
                {
                    opts.Configuration = configuration.GetConnectionString("Redis");
                    opts.InstanceName = $"{appName}-";
                });
            }
            else
            {
                services.AddDistributedCache(configuration);
            }
        }
    }

    [Feature(Required = true,
           Dependencies = new string[] {
            "DataProtection_DistributedCache",
            "HD_SqlLocalization",
            "Contents",
            "Contents_Mvc", "Contents_SqlServer","WebComponents_Mediainfojs",
            "Contents_Dashboard","Contents_Notification", "Contents_Authorization","Contents_Integration","Upload",
            "Dashboard_SqlServer", "Dashboard_Mvc",

            "HumanResource_SqlServer",
            "Workflow_Invoker", "Workflow_DiagramContextFactory",
            //"WebComponents_Upload_AssetStorage",
            "Metadata_SqlServer",
            "Security_SqlServer",
            "Security",
            "Security_Management","Security_SqlServer","Security","Security_Authorization","Security_Authorization_Permissions",
            "Security_Extensions_Group_Zone","Security_Extensions_Group_SqlServer","Security_Authentication","Security_Extensions_Group_Mvc",
            "Security_AccessRestriction","Security_Extensions_Notification","Security_Extensions_Group_ZoneSchedule","Security_AccessRestriction","Security_Extensions_Group",

            "Jobs_SqlServer","Audit_Mvc",
            "AuditV2_SqlServer","States_SqlServer", "States_Mvc",
            "Reports_Mvc", "Reports_SqlServer","Content_Reports", "WebComponents_Upload_AssetStorage"
       })]
    public class StartupDemo : ModuleStartup
    {
        //public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        //{
        //    services.AddResponseCaching();
        //}
        //public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IWebHostEnvironment env)
        //{
        //    app.UseCors();
        //    app.UseResponseCaching();
        //}
    }
}
