using Microsoft.Extensions.Configuration;
using HD.Station.Contents.Data;
using Microsoft.EntityFrameworkCore;
using HD.Station.Contents.Stores;
using HD.Station.Contents.SqlServer.Stores;
using HD.Station.Contents;
using HD.Station;
using HD.Workflow.Core;
using HD.Workflow;
using HD.Station.Contents.Censorship;
using HD.Data;
using System;
using HD.Station.Contents.SqlServer.Store;
using HD.Station.Contents.SqlServer;
using Microsoft.EntityFrameworkCore.Query;

namespace Microsoft.Extensions.DependencyInjection {
    public static class ServiceCollectionExtensions {
        public static IContentsFeatureBuilder UseSqlServer(this IContentsFeatureBuilder builder, IConfigurationRoot configs) {
            var connectionName = builder.Configuration.GetSection("SqlServer:ConnectionName").Get<string>();
            connectionName = connectionName ?? "MediaAssets";
            builder.Services.AddDbContext<ContentsDbContext>(options =>
                options.UseSqlServer(configs.GetConnectionString(connectionName))
                );
            
            builder.Services.AddScoped<IContentStore, ContentStore>();
            //builder.Services.AddScoped<IContentProvider, ContentStore>();
            builder.Services.AddScoped<IContentTypeStore, ContentTypeStore>();
            builder.Services.AddScoped<IProgrammeStore, ProgrammeStore>();
            builder.Services.AddScoped<IProgramChannelStore, ProgramChannelStore>();
            builder.Services.AddScoped<IProgrammeGenreStore, ProgrammeGenreStore>();
            builder.Services.AddScoped<IProgrammeWorkflowStore, ProgrammeWorkflowStore>();
            builder.Services.AddScoped<IChannelStore, ChannelStore>();
            builder.Services.AddScoped<IGenreStore, GenreStore>();
            builder.Services.AddScoped<IContentGenreStore, ContentGenreStore>();
            builder.Services.AddScoped<ISubjectStore, SubjectStore>();
            builder.Services.AddScoped<IContentSubjectStore, ContentSubjectStore>();
            builder.Services.AddScoped<ITargetAudienceStore, TargetAudienceStore>();
            builder.Services.AddScoped<IContentOrganizationalUnitStore, ContentOrganizationalUnitStore>();
            builder.Services.AddScoped<IProgrammeGroupStore, ProgrammeGroupStore>();

			//OTT & ContentEpisode
			builder.Services.AddScoped<IOTTStore, OTTStore>();
			builder.Services.AddScoped<IContentEpisodeStore, ContentEpisodeStore>();

            // Censorship
            builder.Services.AddScoped<IContentApprovalStore, ContentApprovalStore>();
            builder.Services.AddScoped<IContentApprovalStateStore, ContentApprovalStateStore>();
            builder.Services.AddScoped<IApprovalLevelStore, ApprovalLevelStore>();
            builder.Services.AddScoped<IApprovalStateStore, ApprovalStateStore>();
            builder.Services.AddScoped<IApprovalTypeStore, ApprovalTypeStore>();
            builder.Services.AddScoped<IRequestStore, RequestStore>();

            //Log
            builder.Services.AddScoped<IHistoryDownloadStore, HistoryDownloadStore>();
            builder.Services.AddScoped<IContentRunLogsStore, ContentRunLogsStore>();

            builder.Services.AddTransient<IContentQueryBuilder, ContentQueryBuilder>();

            builder.Services.AddTransient<IContentLogStore, ContentLogStore>();

            //Content History
            builder.Services.AddScoped<IAssetDeletedStore, AssetDeletedStore>();
            builder.Services.AddScoped<IContentDeletedStore, ContentDeletedStore>();

            //content channel
            builder.Services.AddScoped<IAgencyStore, AgencyStore>();
            builder.Services.AddScoped<IAccountInfoStore, AccountInfoStore>();
            builder.Services.AddScoped<IContentChannelStore, ContentChannelStore>();

            //Content Tag
            builder.Services.AddScoped<IContentTagStore, ContentTagStore>();

            return builder;
        }

        public static IContentsFeatureBuilder AddWorkflowCensorshipProviderNew(this IContentsFeatureBuilder builder) {
            builder.Services.AddScoped<IActivityProvider, CensorshipProvider>();
            return builder;
        }
    }
}
