using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Metadata.V2;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;

namespace HD.Station.Contents.SqlServer.Metadata.ContentMetadata
{
    public class CollectionFieldProvider : FieldProvider<ContentEpisode>
    {
        private readonly IContentsManager _contentsManager;
        private IOptionsSnapshot<ContentOptions> _contentOptionsSnapshot;
        private ContentOptions Options => _contentOptionsSnapshot.Value;

        public CollectionFieldProvider(IContentsManager contentsManager, IOptionsSnapshot<ContentOptions> contentOptionsSnapshot)
        {
            _contentsManager = contentsManager;
            _contentOptionsSnapshot = contentOptionsSnapshot;
        }

        public override string ReferencedFieldName => "ContentEpisode.CollectionId";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, ContentEpisode model, string culture)
            => throw new NotImplementedException();

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, ContentEpisode model, string culture, FormMode mode)
        {
            var programmeId = Guid.Empty;
            if (model != null)
            {
                var (state, content) = await _contentsManager.GetByIdAsync(model.Id);
                if (state.Succeeded)
                {
                    programmeId = content.ProgrammeId;
                }
            }
            var operation = mode == FormMode.Create ? ContentOperations.Create
                : mode == FormMode.Edit ? ContentOperations.Update
                : ContentOperations.Read;

            var contentTypeId = Options.ContentTypes.DicValue != null && Options.ContentTypes.DicValue.ContainsKey("MAM.ContentCollection") ? Options.ContentTypes.DicValue["MAM.ContentCollection"].Id : null;

            var cTIds = (await _contentsManager.QueryAsync()).Where(m => m.ContentTypeId == contentTypeId && (mode != FormMode.Create && m.ProgrammeId == programmeId)).OrderBy(a => a.Name);
            IEnumerable<ValueOption> wfSelectItems = null;
            if (cTIds.Any())
            {
                wfSelectItems = cTIds.Select(a => new ValueOption { Value = a.Id.ToString(), Text = a.Name }).ToList();



            }

            if (wfSelectItems != null)
            {

                List<ValueOption> wfListItems = null;
                wfListItems = wfSelectItems.ToList();
                wfListItems.Insert(0, new ValueOption { Value = "", Text = "Select a item" });

                return wfListItems;
            }



            return wfSelectItems;
        }

        public override Task SetValueAsync(ClaimsPrincipal user, ContentEpisode model, StringValues value, string culture, FormMode mode) => throw new NotImplementedException();
    }
}
