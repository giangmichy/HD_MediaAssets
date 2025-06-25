using Microsoft.Extensions.Configuration;
using HD.Station.Contents;
using HD.Station.Contents.Manager;
using HD.Station.Contents.Manager.Managers;
using HD.Station;
using HD.Workflow;
using HD.Station.Contents.Workflow;
using HD.Station.MediaAssets.Integration;
using HD.Station.Contents.Manager.Factories;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IContentsFeatureBuilder AddManagers(this IContentsFeatureBuilder builder)
        {

            builder.Services.AddScoped<IContentsManager, ContentsManager>();
            //builder.Services.AddScoped<IContentProvider, ContentsManager>();
            builder.Services.AddScoped<IContentTypeManager, ContentTypeManager>();
            builder.Services.AddScoped<IProgrammeManager, ProgrammeManager>();
            builder.Services.AddScoped<IChannelManager, ChannelManager>();
            builder.Services.AddScoped<IGenreManager, GenreManager>();
            builder.Services.AddScoped<ISubjectManager, SubjectManager>();
            builder.Services.AddScoped<ITargetAudienceManager, TargetAudienceManager>();
            builder.Services.AddScoped<IContentApprovalManager, ContentApprovalManager>();
            builder.Services.AddScoped<IProgrammeGroupManager, ProgrammeGroupManager>();

            //Content Tags
            builder.Services.AddScoped<IContentTagsManager,ContentTagsManager>();

            //OTT & ContentEpisode
            builder.Services.AddScoped<IOTTManager, OTTManager>();
            builder.Services.AddScoped<IContentEpisodeManager, ContentEpisodeManager>();

            //builder.Services.AddScoped<HistoryManager>();

            //Content History
            builder.Services.AddScoped<IAssetDeletedManager, AssetDeletdManager>();
            builder.Services.AddScoped<IContentDeletedManager, ContentDeletedManager>();
            //Content log
            builder.Services.AddScoped<IContentLogManager, ContentLogManager>();
            builder.Services.AddScoped<IContentRunLogsManager, ContentRunLogsManager>();

            //content channel
            builder.Services.AddScoped<IAgencyManager, AgencyManager>();
            builder.Services.AddScoped<IAccountInfoManager, AccountInfoManager>();
            builder.Services.AddScoped<IContentChannelManager, ContentChannelManager>();

            //add contents factory
            builder.Services.AddScoped<IContentsFactory, ContentsFactory>();

            return builder;
        }


        /// <summary>
        /// Add a workflow provider to set content's thumbnail
        /// </summary>
        /// <param name="services"></param>
        /// <returns></returns>
        public static IContentsFeatureBuilder AddContentThumbnailProvider(this IContentsFeatureBuilder builder)
        {
            builder.Services.AddScoped<IActivityProvider, ContentThumbnailProvider>();
            return builder;
        }

    }
}
