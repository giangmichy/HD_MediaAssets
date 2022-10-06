using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Security;
using HD.Station.Security.Data;
using Microsoft.Extensions.Localization;

namespace HD.Station.Contents.Authorization
{
    public class ContentFilterProvider : IContentFilterMAMProvider<Users>
    {
        private readonly IStringLocalizer _localizer;
        public ContentFilterProvider(IStringLocalizer<ContentFilterProvider> localizer)
        {
            _localizer = localizer;
        }
        public async Task<IEnumerable<ValueOption>> GetContentFiltersAsync(Users user)
        {
            var contentFilters = EnumUtil.GetValues(typeof(ContentFilterProfile)).Select(m => new ValueOption { Value = m.IntValue().ToString(), Text = _localizer[m.DisplayValue()].Value }).ToList();
            return contentFilters;
        }
    }
}
