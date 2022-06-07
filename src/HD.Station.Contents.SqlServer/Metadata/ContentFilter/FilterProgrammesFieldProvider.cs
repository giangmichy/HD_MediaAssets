using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Contents.Models;
using HD.Station.Metadata.V2;
using Microsoft.Extensions.Primitives;

namespace HD.Station.Contents.Metadata
{
    public class FilterProgrammesFieldProvider : FieldProvider<AdvanceFilterModel>
    {
        private readonly IProgrammeManager _programmeManager;

        public FilterProgrammesFieldProvider(IProgrammeManager programmeManager)
        {
            _programmeManager = programmeManager;
        }

        public override string ReferencedFieldName => "ContentFilter.ProgrammeIds";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, AdvanceFilterModel model, string culture)
            => throw new NotImplementedException();

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, AdvanceFilterModel model, string culture, FormMode mode)
        {
            var wfIds = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Create)).OrderBy(a => a.Name);
            IEnumerable<ValueOption> wfSelectItems = null;
            if (wfIds.Count() > 0)
            {
                wfSelectItems = wfIds.Select(a => new ValueOption { Value = a.Id.ToString(), Text = a.Name }).ToList();
            }
            return wfSelectItems;
        }

        public override Task SetValueAsync(ClaimsPrincipal user, AdvanceFilterModel model, StringValues value, string culture, FormMode mode)
            => throw new NotImplementedException();

    }
}
