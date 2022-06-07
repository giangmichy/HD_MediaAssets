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
    public class GenresFieldProvider : FieldProvider<Content>
    {
        private readonly IContentGenreStore _store;
        private readonly IGenreStore _genreStore;
        public GenresFieldProvider(IContentGenreStore store, IGenreStore genreStore)
        {
            _store = store;
            _genreStore = genreStore;
        }

        public override string ReferencedFieldName => "Content.Generes";

        public override bool HasCustomValue => true;

        public override bool HasValueOptions => true;

        public override async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
        {
            if (model != null)
            {
                var subjects = await _store.Query().Where(cs => cs.ContentId == model.Id).ToListAsync();
                return new StringValues(subjects.Select(s => s.GenreId.ToString().ToUpper()).ToArray());
            }
            return default;
        }

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        {
            await Task.CompletedTask;
            return _genreStore.Query().Select(s => new ValueOption { Value = s.Id.ToString().ToUpper(), Text = s.Name }).ToList();
        }

        public override async Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
        {
            await _store.SetContentGenresAsync(model.Id, value.Select(s => Guid.TryParse(s, out Guid id) ? id : Guid.Empty).Where(id => id != Guid.Empty).ToArray());
        }

    }
}
