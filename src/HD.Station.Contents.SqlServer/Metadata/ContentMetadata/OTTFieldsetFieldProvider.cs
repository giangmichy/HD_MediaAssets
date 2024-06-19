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
    public class OTTFieldsetFieldProvider : FieldsetFieldProvider<Content>
    {
        public override string ReferencedFieldName => "OTT";

        public override bool CanSave => _fieldsetProvider.CanSave;

        private IFieldsetProvider<OTT> _fieldsetProvider;

        public OTTFieldsetFieldProvider(IFieldsetProvider<OTT> fieldsetProvider)
        {
            _fieldsetProvider = fieldsetProvider;
        }

        public override Task PopulateAsync(MetadataFieldSetRenderModel fieldset, Content model, string culture, FormMode mode)
            => _fieldsetProvider.PopulateAsync(fieldset, model?.OTT, culture, mode);
        public override async Task<Content> SaveAsync<TEdit, TKey>(MetadataFieldSetRenderModel fieldset, Content aggregate, TEdit editModel, IFormCollection form, FormMode mode) {
            editModel.Id = CastId<TKey, Content, Guid>(aggregate);
            aggregate.OTT = await _fieldsetProvider.SaveAsync<TEdit, TKey>(fieldset, editModel, form, mode, false);
            return aggregate;
        }
        public override Task UpdateModelFieldsAsync<TEdit>(MetadataFieldSetRenderModel fieldset, Content model, TEdit editModel, IFormCollection form, FormMode mode)
            => _fieldsetProvider.UpdateModelFieldsAsync(fieldset, model?.OTT, editModel, form, mode, false);
    }
}
