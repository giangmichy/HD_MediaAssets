using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Metadata.V2;
using Microsoft.Extensions.Primitives;

namespace HD.Station.Contents.Metadata
{
    public class ProgrammeFieldProvider : FieldProvider<Content>
    {
        private readonly IProgrammeManager _programmeManager;

        public ProgrammeFieldProvider(IProgrammeManager programmeManager)
        {
            _programmeManager = programmeManager;
        }

        public override string ReferencedFieldName => "Content.ProgrammeId";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
            => throw new NotImplementedException();

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        {
            var operation = mode == FormMode.Create ? ContentOperations.Create
                : mode == FormMode.Edit ? ContentOperations.Update
                : ContentOperations.Read;
            var wfIds = (await _programmeManager.GetAuthorizedProgrammesAsync(operation)).OrderBy(a => a.Name);
            IEnumerable<ValueOption> wfSelectItems = null;
            if (wfIds.Count() > 0)
            {
                wfSelectItems = wfIds.Select(a => new ValueOption { Value = a.Id.ToString(), Text = a.Name }).ToList();
            }
            return wfSelectItems;
        }

        public override Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
            => throw new NotImplementedException();

    }
}
