using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Metadata;
using HD.Station.Metadata.V2;
using HD.Station.Metadata.V2.Models;
using Microsoft.AspNetCore.Http;

namespace HD.Station.Contents.Metadata
{

    public class ContentFieldsetProvider : FieldsetProvider<Content>
    {
        private readonly IContentsManager _contentsManager;

        public override bool CanSave => true;

        public ContentFieldsetProvider(IEnumerable<IFieldProvider<Content>> dataProviders,
            IHttpContextAccessor contextAccessor,
            IContentsManager contentsManager)
            : base(dataProviders, contextAccessor)
        {
            _contentsManager = contentsManager;
        }

        protected override async Task<Content> CreateAsync(Content model)
        {
            var (state, content) = await _contentsManager.CreateAsync(model);
            state.ThrowIfNotSuccess();
            return content;
        }
        protected override async Task<Content> GetModelAsync<TEdit, TKey>(TEdit editModel, FormMode mode)
        {
            if (mode == FormMode.Create)
            {
                return new Content();
            }
            else
            {
                var id = CastId<Guid, TEdit, TKey>(editModel);

                var (state, model) = await _contentsManager.GetByIdAsync(id, mode == FormMode.Details
                    ? ContentOperations.Read
                    : ContentOperations.Update);
                state.ThrowIfNotSuccess();
                return model;
            }
        }
        protected override async Task UpdateAsync(Content model)
        {
            (await _contentsManager.UpdateAsync(model)).ThrowIfNotSuccess();
        }

        protected override Task<bool> PopulateValueOptionsAsync(MetadataFieldRenderModel field, Content model, string culture) => Task.FromResult(false);
    }
}
