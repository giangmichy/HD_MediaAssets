using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Metadata.V2;
using Microsoft.Extensions.Primitives;

namespace HD.Station.Contents.Metadata
{
    public class ProgrammeGroupFieldProvider : FieldProvider<Content>
    {
        private readonly IProgrammeGroupManager _programmeGroupManager;
        private readonly IProgrammeManager _programmeManager;

        public ProgrammeGroupFieldProvider(IProgrammeGroupManager programmeGroupManager, IProgrammeManager programmeManager)
        {
            _programmeGroupManager = programmeGroupManager;
            _programmeManager = programmeManager;
        }

        public override string ReferencedFieldName => "Content.ProgrammeGroupId";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
            => throw new NotImplementedException();

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        {
            var operation = mode == FormMode.Create ? ContentOperations.Create
                : mode == FormMode.Edit ? ContentOperations.Update
                : ContentOperations.Read;
            var channelId = model["ChannelId"];
            var wfIds = (await _programmeGroupManager.QueryAsync());
            if (channelId != null)
            {
                var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false);
                var programmeGroupsId = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == Guid.Parse(channelId.ToString())) && p.ProgrammeGroupId != null).Select(p => p.ProgrammeGroupId);
                wfIds = wfIds.Where(m => programmeGroupsId.Contains(m.Id));
            }
            IEnumerable<ValueOption> wfSelectItems = null;
            
            if (wfIds.Any())
            {
                wfSelectItems = wfIds.Select(a => new ValueOption { Value = a.Id.ToString(), Text = a.Name }).OrderBy(a => a.Text).ToList();
            }
            return wfSelectItems;
        }

        public override Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
            => throw new NotImplementedException();

    }
}
