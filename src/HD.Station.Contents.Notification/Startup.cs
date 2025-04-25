using HD.Station.Contents.Notification.Commands;
using HD.Station.Contents.Stores;
using HD.Station.Notification;
using HD.Workflow.Extensions.Notification;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Newtonsoft.Json;

namespace HD.Station.Contents.Notification
{
    [Feature(Dependencies = new[] { "Contents", "Notification" })]
    public class Startup : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddContentNotificationServives()
                .AddWorkflowNotificationServices(configuration.GetSection("HD:Station:MediaAssets:Workflow"))
                ;

            services.TryAddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();
        }

        public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IWebHostEnvironment env)
        {
            routes.MapGet("/api/contents/notification/get-approvers-email", WorkflowHelperHandler.HandleApproversEmailAsync);
            routes.MapGet("/api/contents/notification/get-managers-email", WorkflowHelperHandler.HandleManagersEmailAsync);
        }
    }

    [Feature(Name = "Contents_Notification_V2", Dependencies = new[] { "Contents", "Notification" })]
    public class Startup2 : ModuleStartup
    {
        public override void ConfigureServices(IServiceCollection services, IMvcBuilder mvc, IConfigurationRoot configuration)
        {
            services.AddContentNotificationServives_V2()
                .AddWorkflowNotificationServices(configuration.GetSection("HD:Station:MediaAssets:Workflow"))
                ;
            services.TryAddScoped<IRazorViewToStringRenderer, RazorViewToStringRenderer>();
        }

        public override void Configure(IApplicationBuilder app, IEndpointRouteBuilder routes, IWebHostEnvironment env)
        {
            routes.MapGet("/api/contents/notification/get-approvers-email", WorkflowHelperHandler.HandleApproversEmailAsync);
            routes.MapGet("/api/contents/notification/get-managers-email", WorkflowHelperHandler.HandleManagersEmailAsync);
        }
    }

    internal static class WorkflowHelperHandler
    {
        public static async Task HandleApproversEmailAsync(HttpContext context)
        {
            var mediator = context.RequestServices.GetRequiredService<IMediator>();
            var contentId = context.Request.Query["contentId"].ToString();
            var activityKey = context.Request.Query["activityKey"].ToString();
            if (string.IsNullOrEmpty(contentId) || !Guid.TryParse(contentId, out var id) || string.IsNullOrEmpty(activityKey))
            {
                await context.Response.WriteAsync("Invalid parameters");
                return;
            }
            var rs = await mediator.Send(new GetApproversEmailCommand
            {
                ContentId = id,
                ActivityKey = activityKey
            });
            await context.Response.WriteAsync(JsonConvert.SerializeObject(rs));
        }

        public static async Task HandleManagersEmailAsync(HttpContext context)
        {
            var mediator = context.RequestServices.GetRequiredService<IMediator>();
            var contentId = context.Request.Query["contentId"].ToString();
            var provider = context.Request.Query["provider"].ToString();
            if (string.IsNullOrEmpty(contentId) || !Guid.TryParse(contentId, out var id))
            {
                await context.Response.WriteAsync("Invalid parameters");
                return;
            }
            var request = new GetApprovedOrApproversEmailCommand
            {
                ContentId = id,
                Providers = Array.Empty<Guid>()
            };
            if (string.IsNullOrEmpty(provider) && Guid.TryParse(provider, out var providerId))
            {
                request.Providers = new[] { providerId };
            }

            var rs = await mediator.Send(request);
            await context.Response.WriteAsync(JsonConvert.SerializeObject(rs));
        }
    }
}
