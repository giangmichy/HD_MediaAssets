using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Stores;
using Microsoft.Extensions.Primitives;
using System.Linq;
using HD.Station.Contents.Data;
using Microsoft.EntityFrameworkCore;
using HD.Station.Metadata.V2;
using HD.Station.Contents.Models;

namespace HD.Station.Contents.Metadata
{
    public class FilterSubjectsFieldProvider : FieldProvider<AdvanceFilterModel>
    {
        private readonly ISubjectStore _subjectStore;
        public FilterSubjectsFieldProvider(ISubjectStore subjectStore)
        {
            _subjectStore = subjectStore;
        }

        public override string ReferencedFieldName => "ContentFilter.SubjectIds";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, AdvanceFilterModel model, string culture)
            => throw new NotImplementedException();

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, AdvanceFilterModel model, string culture, FormMode mode)
        {
            await Task.CompletedTask;
            return _subjectStore.Query().Select(s => new ValueOption { Value = s.Id.ToString().ToUpper(), Text = s.Name }).ToList();
        }

        public override Task SetValueAsync(ClaimsPrincipal user, AdvanceFilterModel model, StringValues value, string culture, FormMode mode)
            => throw new NotImplementedException();

    }
}
