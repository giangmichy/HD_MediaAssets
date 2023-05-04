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

namespace HD.Station.Contents.Metadata
{
    public class SubjectsFieldProvider : FieldProvider<Content>
    {
        private readonly IContentSubjectStore _store;
        private readonly ISubjectStore _subjectStore;
        public SubjectsFieldProvider(IContentSubjectStore store, ISubjectStore subjectStore)
        {
            _store = store;
            _subjectStore = subjectStore;
        }

        public override string ReferencedFieldName => "Content.Subjects";

        public override bool HasCustomValue => true;

        public override bool HasValueOptions => true;

        public override async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
        {
            if (model != null)
            {
                var subjects = await _store.Query().Where(cs => cs.ContentId == model.Id && !cs.Subject.Disabled).ToListAsync();
                return new StringValues(subjects.Select(s => s.SubjectId.ToString().ToUpper()).ToArray());
            }
            return default;
        }

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        {
            await Task.CompletedTask;
            return _subjectStore.Query().Where(m=>!m.Disabled).Select(s => new ValueOption { Value = s.Id.ToString().ToUpper(), Text = s.Name }).ToList();
        }

        public override async Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
        {
            await _store.SetContentSubjectsAsync(model.Id, value.Select(s => Guid.TryParse(s, out Guid id) ? id : Guid.Empty).Where(id => id != Guid.Empty).ToArray());
        }

    }
}
