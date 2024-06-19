using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Metadata.V2.Models;
using HD.Station.Metadata;
using HD.Station.Metadata.V2;
using Microsoft.AspNetCore.Http;

namespace HD.Station.Contents.Metadata
{
    public class EpisodeFieldsetFieldProvider : FieldsetFieldProvider<Content>
    {
        public override string ReferencedFieldName => "Episode";

        public override bool CanSave => _fieldsetProvider.CanSave;

        private IFieldsetProvider<ContentEpisode> _fieldsetProvider;

        public EpisodeFieldsetFieldProvider(IFieldsetProvider<ContentEpisode> fieldsetProvider)
        {
            _fieldsetProvider = fieldsetProvider;
        }

        public override Task PopulateAsync(MetadataFieldSetRenderModel fieldset, Content model, string culture, FormMode mode)
        {
            return _fieldsetProvider.PopulateAsync(fieldset, model?.Episode, culture, mode);
        }
        public override async Task<Content> SaveAsync<TEdit, TKey>(MetadataFieldSetRenderModel fieldset, Content aggregate, TEdit editModel, IFormCollection form, FormMode mode)
        {
            editModel.Id = CastId<TKey, Content, Guid>(aggregate);
            aggregate.Episode = await _fieldsetProvider.SaveAsync<TEdit, TKey>(fieldset, editModel, form, mode, false);
            return aggregate;
        }
        public override Task UpdateModelFieldsAsync<TEdit>(MetadataFieldSetRenderModel fieldset, Content model, TEdit editModel, IFormCollection form, FormMode mode) =>
            _fieldsetProvider.UpdateModelFieldsAsync(fieldset, model?.Episode, editModel, form, mode, false);
    }
}
