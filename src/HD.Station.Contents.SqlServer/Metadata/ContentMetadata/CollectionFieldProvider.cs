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
        private readonly IContentEpisodeManager _contentEpisodeManager;
        private IOptionsSnapshot<ContentOptions> _contentOptionsSnapshot;
        private ContentOptions Options => _contentOptionsSnapshot.Value;

        public CollectionFieldProvider(IContentsManager contentsManager, IContentEpisodeManager contentEpisodeManager, IOptionsSnapshot<ContentOptions> contentOptionsSnapshot)
        {
            _contentsManager = contentsManager;
            _contentEpisodeManager = contentEpisodeManager;
            _contentOptionsSnapshot = contentOptionsSnapshot;
        }

        public override string ReferencedFieldName => "ContentEpisode.CollectionId";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, ContentEpisode model, string culture)
            => throw new NotImplementedException();

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, ContentEpisode model, string culture, FormMode mode)
        {
            var containerId = "";
            var programmeId = Guid.Empty;
            if (model != null)
            {
                containerId = model["ContainerId"]?.ToString() ?? "";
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
            var collectionIds = (await _contentEpisodeManager.QueryAsync())
                    .Where(c => !string.IsNullOrEmpty(
                    ContentDbFunctions.JsonValue(c.SerializedProperties, "lax $.ContainerId"))
                    && ContentDbFunctions.JsonValue(c.SerializedProperties, $"lax $.ContainerId") == containerId);
            var cTIds = (await _contentsManager.QueryAsync())
                .Where(m => m.ContentTypeId == contentTypeId && (mode != FormMode.Create && m.ProgrammeId == programmeId)&& collectionIds.Select(c => c.Id).Contains(m.Id) && m.Status != MediaStatus.Removed)
                .OrderByDescending(a => a.CreatedDate);
            IEnumerable<ValueOption> wfSelectItems = null;
            if (cTIds.Any())
            {
                wfSelectItems = cTIds.Select(a => new ValueOption { Value = a.Id.ToString(), Text = a.Name }).ToList();
            }

            if (wfSelectItems != null)
            {

                List<ValueOption> wfListItems = null;
                wfListItems = wfSelectItems.ToList();

                return wfListItems;
            }



            return wfSelectItems;
        }

        public override Task SetValueAsync(ClaimsPrincipal user, ContentEpisode model, StringValues value, string culture, FormMode mode) => throw new NotImplementedException();
    }
}
