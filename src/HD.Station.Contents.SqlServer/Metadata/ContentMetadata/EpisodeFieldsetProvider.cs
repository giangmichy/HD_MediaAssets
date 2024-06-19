using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Metadata;
using Microsoft.AspNetCore.Http;
using HD.Station.Metadata.V2;
using HD.Station.Metadata.V2.Models;

namespace HD.Station.Contents.Metadata
{
    public class EpisodeFieldsetProvider : FieldsetProvider<ContentEpisode>
    {
        private readonly IContentEpisodeManager _contentEpisodeManager;

        public override bool CanSave => true;

        public EpisodeFieldsetProvider(IEnumerable<IFieldProvider<ContentEpisode>> dataProviders,
            IHttpContextAccessor contextAccessor,
            IContentEpisodeManager contentEpisodeManager)
            : base(dataProviders, contextAccessor)
        {
            _contentEpisodeManager = contentEpisodeManager;
        }

        protected override async Task<ContentEpisode> CreateAsync(ContentEpisode model)
        {
            var (state, episode) = await _contentEpisodeManager.AddAsync(model);
            state.ThrowIfNotSuccess();
            return episode;
        }



        protected override async Task<ContentEpisode> GetModelAsync<TEdit, TKey>(TEdit editModel, FormMode mode)
        {
            if (mode == FormMode.Create)
            {
                // Id of ContentEpisode is same as Content.Id
                return new ContentEpisode { Id = CastId<Guid, TEdit, TKey>(editModel) };
            }
            else
            {
                var id = CastId<Guid, TEdit, TKey>(editModel);
                var (state, model) = await _contentEpisodeManager.GetByIdAsync(id, mode == FormMode.Details
                        ? ContentOperations.Read
                        : ContentOperations.Update);
                state.ThrowIfNotSuccess();
                return model;
            }
        }
        protected override async Task UpdateAsync(ContentEpisode model)
        {
            (await _contentEpisodeManager.UpdateAsync(model)).ThrowIfNotSuccess();
        }

        protected override Task<bool> PopulateValueOptionsAsync(MetadataFieldRenderModel field, ContentEpisode model, string culture) => Task.FromResult(false);
    }
}
