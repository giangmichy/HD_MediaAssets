using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.TVAD.Web.Infrastructure
{
    public static class IdentityConfigure
    {
		public static void IdentityConfigureServices(this IServiceCollection services)
		{
			// Add framework services.			

			services.AddScoped<IPasswordHasher<HD.TVAD.Entities.Entities.Security.User>, HD.TVAD.Processing.Identity.PasswordHasher<HD.TVAD.Entities.Entities.Security.User>>();
			services.AddScoped<IUserPasswordStore<HD.TVAD.Entities.Entities.Security.User>, HD.TVAD.Processing.Identity.UserStore<HD.TVAD.Entities.Entities.Security.User>>();
			services.AddScoped<IUserRoleStore<HD.TVAD.Entities.Entities.Security.User>, HD.TVAD.Processing.Identity.UserStore<HD.TVAD.Entities.Entities.Security.User>>();

			services.AddScoped<IAuthorizationServices, AuthorizationServices>();
			services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();

			services.Configure<IdentityOptions>(options =>
			{
				options.Password.RequireDigit = true;
				options.Password.RequiredLength = 6;
				options.Password.RequireLowercase = false;
				options.Password.RequireNonAlphanumeric = false;
				options.Password.RequireUppercase = false;

				options.Lockout.MaxFailedAccessAttempts = 10;
				options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
				//options.Cookies.ApplicationCookie.ExpireTimeSpan = TimeSpan.FromDays(1);
				//options.Cookies.ApplicationCookie.SlidingExpiration = true;
				//options.Cookies.ApplicationCookie.CookieSecure = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
				//options.Cookies.ApplicationCookie.LoginPath = "/Home/Auth/LogIn";
				//options.Cookies.ApplicationCookie.LogoutPath = "/Home/Auth/Logout";
				//options.Cookies.ApplicationCookie.AccessDeniedPath = "/Home/Auth/AccessDenied";
				//options.Cookies.ApplicationCookie.Events = new CookieAuthenticationEvents()
				//{
				//	OnValidatePrincipal = (CookieValidatePrincipalContext context) => Task.CompletedTask,
				//};
			});

			services.AddIdentity<Entities.Entities.Security.User, HD.TVAD.Entities.Entities.Security.Permission>()
				.AddUserStore<Processing.Identity.UserStore<HD.TVAD.Entities.Entities.Security.User>>()
				.AddRoleStore<HD.TVAD.Processing.Identity.RoleStore<HD.TVAD.Entities.Entities.Security.Permission>>()
				.AddDefaultTokenProviders();

			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
				options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
			}).AddCookie(options => {
				options.LoginPath = new Microsoft.AspNetCore.Http.PathString("/Home/Auth/LogIn");
				options.LogoutPath = new Microsoft.AspNetCore.Http.PathString("/Home/Auth/Logout");
			});
		}
	}
}
