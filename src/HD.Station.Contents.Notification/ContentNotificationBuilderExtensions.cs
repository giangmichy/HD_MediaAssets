using HD.Station;
using HD.Station.Contents;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;
using HD.Station.Notification;
using HD.Station.Notification.Assets;
using HD.Station.Notification.Extensions.Audit;
using HD.Station.Notification_V2.DependencyInjection;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ContentNotificationBuilderExtensions
    {
        #region Feature builder
        //public static INotificationBuilder AddContentNotificationHandlers(this INotificationBuilder builder)
        //{
        //    builder.AddDefaultNotificationHandler_V1<ContentChangeEvent, Content>();

        //    return builder;
        //}

        public static INotificationProcessingBuilder AddContentNotificationProcessor(this INotificationProcessingBuilder builder)
        {
            builder.Services.AddScoped<INotificationProcessor<DataEventProcessingContext>, ContentChangeDataEventProcessor>();
            builder.RegisterNotificationEvent<ContentChangeEvent>();

            builder.Services.AddScoped<INotificationHandler, ContentMaterialStatusNoticeHandler>();
            builder.Services.AddScoped<INotificationProcessor<NotificationProcessingContext>, ContentMaterialStatusNoticeProcessor>();
            builder.RegisterNotificationEvent<ContentMaterialNoticeEvent>();

            builder.Services.AddScoped<INotificationHandler, AssetMaterialStatusNoticeHandler>();
            builder.Services.AddScoped<INotificationProcessor<NotificationProcessingContext>, AssetMaterialStatusNoticeProcessor>();
            builder.RegisterNotificationEvent<AssetMaterialNoticeEvent>();

            return builder;
        }
        #endregion

        #region Module startup
        public static IServiceCollection AddContentNotificationServives(this IServiceCollection services)
        {
            services.AddDefaultNotificationHandler_V1<ContentChangeEvent, Content,Guid>();

            services.AddScoped<INotificationProcessor<DataEventProcessingContext>, ContentChangeDataEventProcessor>();
            services.RegisterNotificationEvent<ContentChangeEvent>();

            services.AddScoped<INotificationHandler, ContentMaterialStatusNoticeHandler>();
            services.AddScoped<INotificationProcessor<NotificationProcessingContext>, ContentMaterialStatusNoticeProcessor>();
            services.RegisterNotificationEvent<ContentMaterialNoticeEvent>();

            services.AddScoped<INotificationHandler, AssetMaterialStatusNoticeHandler>();
            services.AddScoped<INotificationProcessor<NotificationProcessingContext>, AssetMaterialStatusNoticeProcessor>();
            services.RegisterNotificationEvent<AssetMaterialNoticeEvent>();

            return services;
        }

        public static IServiceCollection AddContentNotificationServives_V2(this IServiceCollection services)
        {
            services.AddDefaultNotificationHandler_V2<ContentChangeEvent, Content>();

            services.AddScoped<INotificationProcessor<DataEventProcessingContext>, ContentChangeDataEventProcessor>();
            services.RegisterNotificationEvent<ContentChangeEvent>();

            services.AddScoped<INotificationHandler, ContentMaterialStatusNoticeHandler>();
            services.AddScoped<INotificationProcessor<NotificationProcessingContext>, ContentMaterialStatusNoticeProcessor>();
            services.RegisterNotificationEvent<ContentMaterialNoticeEvent>();

            services.AddScoped<INotificationHandler, AssetMaterialStatusNoticeHandler>();
            services.AddScoped<INotificationProcessor<NotificationProcessingContext>, AssetMaterialStatusNoticeProcessor>();
            services.RegisterNotificationEvent<AssetMaterialNoticeEvent>();

            return services;
        }

        #endregion
    }
}
