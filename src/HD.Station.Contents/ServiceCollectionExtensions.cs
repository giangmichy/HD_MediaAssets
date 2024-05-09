using HD.Station.Contents;
using HD.Station.Contents.Data;
using HD.Station.Contents.Metadata;
using HD.Station.Contents.Models;
using HD.Station.Contents.SqlServer.Metadata.ContentMetadata;
using HD.Station.Contents.ViewServices;
using HD.Station.Metadata.V2;

namespace Microsoft.Extensions.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IContentsFeatureBuilder AddViewServices(this IContentsFeatureBuilder builder)
        {
            builder.Services.AddScoped<ProgrammeViewService>();
            //builder.Services.AddScoped<IMetadataDataProvider, ContentSubjectsMetadataProvider>();

            #region Filter
            builder.Services.AddScoped<IFieldsetProvider<AdvanceFilterModel>, ContentFilterFieldsetProvider>();
            builder.Services.AddScoped<IFieldsetFieldProvider<AdvanceFilterModel>,
           ContentFilterEpisodeFieldsetFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<AdvanceFilterModel>, FilterGenresFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<AdvanceFilterModel>, FilterGroupsFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<AdvanceFilterModel>, FilterProgrammesFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<AdvanceFilterModel>, FilterSubjectsFieldProvider>();
            #endregion


            #region Content episode
            builder.Services.AddScoped<IFieldsetProvider<ContentEpisode>, EpisodeFieldsetProvider>();
            builder.Services.AddScoped<IFieldsetProvider<OTT>, OTTFieldsetProvider>();
            builder.Services.AddScoped<IFieldsetFieldProvider<Content>, EpisodeFieldsetFieldProvider>();
            builder.Services.AddScoped<IFieldsetFieldProvider<Content>, OTTFieldsetFieldProvider>();
            #endregion

            #region Content
            builder.Services.AddScoped<IFieldsetProvider<Content>, ContentFieldsetProvider>();

            builder.Services.AddScoped<IFieldProvider<Content>, WorkflowFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, ProgrammeFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, ProgrammeGroupFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, SubjectsFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, GenresFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, DurationFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, MaterialStatusFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, ContentTypeFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, ChannelFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, GenreForEPGFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<Content>, FolderPathFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<ContentEpisode>, ContainerFieldProvider>();
            builder.Services.AddScoped<IFieldProvider<ContentEpisode>, CollectionFieldProvider>();
            #endregion

            return builder;
        }
    }
}
