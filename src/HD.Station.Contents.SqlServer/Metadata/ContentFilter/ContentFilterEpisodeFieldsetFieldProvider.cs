using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Contents.Metadata;
using HD.Station.Contents.Models;
using HD.Station.Metadata;
using HD.Station.Metadata.V2;
using HD.Station.Metadata.V2.Models;
using Microsoft.AspNetCore.Http;

namespace HD.Station.Contents.Metadata
{
    public class ContentFilterEpisodeFieldsetFieldProvider : FieldsetFieldProvider<AdvanceFilterModel>
    {
        public override string ReferencedFieldName => "ContentEpisode";

        public override bool CanSave => false;

        private IFieldsetProvider<ContentEpisode> _fieldsetProvider;

        public ContentFilterEpisodeFieldsetFieldProvider(IFieldsetProvider<ContentEpisode> fieldsetProvider)
        {
            _fieldsetProvider = fieldsetProvider;
        }

        public override Task PopulateAsync(MetadataFieldSetRenderModel fieldset, AdvanceFilterModel model, string culture, FormMode mode)
        {
            return _fieldsetProvider.PopulateAsync(fieldset, model?.ContentEpisode, culture, mode);
        }
        public override Task<AdvanceFilterModel> SaveAsync<TEdit, TKey>(MetadataFieldSetRenderModel fieldset, AdvanceFilterModel aggregate, TEdit editModel, IFormCollection form, FormMode mode)
            => throw new NotImplementedException();
        public override Task UpdateModelFieldsAsync<TEdit>(MetadataFieldSetRenderModel fieldset, AdvanceFilterModel model, TEdit editModel, IFormCollection form, FormMode mode) =>
            _fieldsetProvider.UpdateModelFieldsAsync(fieldset, model?.ContentEpisode, editModel, form, mode, false);
    }
}
