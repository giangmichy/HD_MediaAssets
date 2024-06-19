using System;
using System.Collections.Generic;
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
    public class OTTFieldsetProvider : FieldsetProvider<OTT>
    {
        private IOTTManager _oTTManager;

        public override bool CanSave => true;

        public OTTFieldsetProvider(IEnumerable<IFieldProvider<OTT>> dataProviders, IHttpContextAccessor contextAccessor,
            IOTTManager oTTManager) : base(dataProviders, contextAccessor)
        {
            _oTTManager = oTTManager;
        }

        protected override async Task<OTT> CreateAsync(OTT model) {
            var (state, ott) = await _oTTManager.AddAsync(model);
            state.ThrowIfNotSuccess();
            return ott;
        }
        protected override async Task<OTT> GetModelAsync<TEdit, TKey>(TEdit editModel, FormMode mode) {
            if (mode == FormMode.Create)
            {
                // Id of OTT is same as Content.Id
                return new OTT { Id = CastId<Guid, TEdit, TKey>(editModel) };
            }
            else
            {
                var id =  CastId<Guid, TEdit, TKey>(editModel);
                var (state, model) = await _oTTManager.GetByIdAsync(id, mode == FormMode.Details
                        ? ContentOperations.Read
                        : ContentOperations.Update);
                state.ThrowIfNotSuccess();
                return model;
            }
        }
        protected override async Task UpdateAsync(OTT model) {
            (await _oTTManager.UpdateAsync(model)).ThrowIfNotSuccess(); 
        }

        protected override Task<bool> PopulateValueOptionsAsync(MetadataFieldRenderModel field, OTT model, string culture) => Task.FromResult(false);
    }
}
