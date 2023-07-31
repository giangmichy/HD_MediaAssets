using System.Linq;
using HD.Station.Contents.Authorization;
using HD.Station.Security;
using HD.Station.Security.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ContentAuthorizationServiceCollectionExtensions
    {

        public static IContentSecurityBuilder AddContentSecurity(this ISecurityFeatureBuilder builder)
        {
            return builder.Services.AddContentSecurity(builder.Configuration.GetSection("ContentAuthorizationOptions"));
        }

        public static IContentSecurityBuilder AddContentSecurity(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ContentAuthorizationOptions>(
                configuration);
            services.AddScoped<ContentApprovalChecker>();
            return new DefaultContentSecurityBuilder(services, configuration);
        }

        public static IContentSecurityBuilder AddProgammeAuthorization(this IContentSecurityBuilder builder)
        {
            builder.Services.AddScoped<ProgrammeClaimsManager>();

            builder.Services.AddScoped<IResourceAssignment, GroupProgrammeAssignment>();

            return builder;
        }


        /// <summary>
        /// Add services for authorize content by group. Add after AddSecurityGroup()
        /// </summary>
        /// <param name="builder"></param>
        /// <returns></returns>
        public static IContentSecurityBuilder AddGroupContentAuthorization(this IContentSecurityBuilder builder)
        {
            var existing = builder.Services.Where(s => s.ImplementationType == typeof(HD.Station.Security.Services.GroupClaimsManager)).ToList();
            foreach (var s in existing)
            {
                builder.Services.Remove(s);
            }

            builder.Services.AddScoped<IResourceClaimsManager, GroupClaimsManager>();// for user assigment
            builder.Services.AddScoped<GroupClaimsManager>();
            builder.Services.AddScoped<IResourceAssignment, GroupGroupsAssignment>();

            builder.Services.AddScoped<IContentFilterMAMProvider<Users>, ContentFilterProvider>();
            return builder;
        }


        public static IContentSecurityBuilder AddAuthorizationHandlers(this IContentSecurityBuilder builder)
        {

            builder.Services.AddScoped<IAuthorizationHandler, ContentAuthorizationHandler>();
            builder.Services.AddScoped<IAuthorizationHandler, ProgrammeContentAuthorizationHandler>();
            builder.Services.AddScoped<IAuthorizationHandler, ContentsGroupAuthorizationHandler>();
            builder.Services.AddScoped<ContentAuthorizationHandler>();
            builder.Services.AddScoped<IAuthorizationHandler, AssetProgrammeAuthorizationHandler>();
            return builder;
        }

        public static IContentSecurityBuilder AddWorkflowAuthorizationHandlers(this IContentSecurityBuilder builder)
        {
            //handle authorization when workflow processing, notification
            builder.Services.AddScoped<IAuthorizationHandler, ActivityInstanceAuthorizationHandler>();
            builder.Services.AddScoped<IAuthorizationHandler, ContentWorkflowAuthorizationHandler>();
            builder.Services.AddScoped<IAuthorizationHandler, GroupContentWorkflowAuthorizationHandler>();
            return builder;
        }

        public static IContentSecurityBuilder AddGroupAuthorizationHandlers(this IContentSecurityBuilder builder)
        {
            builder.Services.AddScoped<IAuthorizationHandler, GroupContentAuthorizationHandler>();
            builder.Services.AddScoped<IAuthorizationHandler, GroupActivityInstanceAuthorizationHandler>();
            builder.Services.AddScoped<GroupContentAuthorizationHandler>();
            return builder;
        }

    }
}
