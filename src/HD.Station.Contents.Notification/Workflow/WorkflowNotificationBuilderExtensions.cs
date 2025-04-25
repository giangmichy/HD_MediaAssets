using HD.Station;
using HD.Station.Contents.Notification.CommandHandlers;
using HD.Station.Contents.Notification.Commands;
using HD.Station.Notification;
using HD.Workflow;
using HD.Workflow.Extensions.Notification;
using Juice;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class WorkflowNotificationBuilderExtensions
    {
        public static INotificationBuilder AddWorkflowHandler(this INotificationBuilder builder)
        {
            builder.Services.AddScoped<INotificationHandler, WorkflowNotificationHandler>();
            return builder;
        }

        public static INotificationProcessingBuilder AddWorkflowProcessor(this INotificationProcessingBuilder builder)
        {

            builder.Services.AddScoped<INotificationProcessor<NotificationProcessingContext>, WorkflowNotificationProcessor>();
            builder.RegisterNotificationEvent<WorkflowNotification>();

            return builder;
        }

        #region Module startup
        /// <summary>
        ///  Handle workflow state change to add content logs, notification...
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IServiceCollection AddWorkflowNotificationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<WorkflowNotificationOptions>(configuration);
            // Handle workflow state change to add content logs
            services.AddScoped<INotificationHandler, WorkflowStateChangeHandler>();

            // Handler workflow event to notification
            services.AddScoped<INotificationHandler, WorkflowNotificationHandler>();
            services.AddScoped<INotificationProcessor<NotificationProcessingContext>, WorkflowNotificationProcessor>();
            services.AddScoped<WorkflowNotificationHelper>();

            services.AddScoped<IRequestHandler<GetApproversEmailCommand, IOperationResult<IEnumerable<string>>>,GetApproversEmailCommandHandler>();
            services.AddScoped<IRequestHandler<GetApprovedOrApproversEmailCommand, IOperationResult<IEnumerable<string>>>, GetApprovedOrApproversEmailCommandHandler>();

            services.RegisterNotificationEvent<WorkflowNotification>();

            return services;
        }

        #endregion
    }
}
