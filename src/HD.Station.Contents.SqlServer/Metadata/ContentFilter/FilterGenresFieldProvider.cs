using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Stores;
using Microsoft.Extensions.Primitives;
using System.Linq;
using HD.Station.Metadata.V2;
using HD.Station.Contents.Models;

namespace HD.Station.Contents.Metadata
{
    public class FilterGenresFieldProvider : FieldProvider<AdvanceFilterModel>
    {
        private readonly IContentGenreStore _store;
        private readonly IGenreStore _genreStore;

        public FilterGenresFieldProvider(IContentGenreStore store, IGenreStore genreStore)
        {
            _store = store;
            _genreStore = genreStore;
        }

        public override string ReferencedFieldName => "ContentFilter.GenreIds";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, AdvanceFilterModel model, string culture)
            => throw new NotImplementedException();

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, AdvanceFilterModel model, string culture, FormMode mode)
        {
            await Task.CompletedTask;
            return _genreStore.Query().Select(s => new ValueOption { Value = s.Id.ToString().ToUpper(), Text = s.Name }).ToList();
        }

        public override Task SetValueAsync(ClaimsPrincipal user, AdvanceFilterModel model, StringValues value, string culture, FormMode mode)
            => throw new NotImplementedException();

    }
}
