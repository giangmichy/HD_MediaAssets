using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;
using HD.Station.Notification;
using HD.Station.Notification_V2.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Integration.EventHandler
{
    public static class ContentNotificationServiceCollectionExtensions
    {
        public static IServiceCollection AddContentNotificationServives(this IServiceCollection services)
        {
            services.AddScoped<INotificationProcessor<NotificationProcessingContext>, ContentIntegrationNoticeProcessor>();
            services.AddDefaultNotificationHandler_V1<ContentEvent, Content, Guid>();
            return services;
        }
    }
}
