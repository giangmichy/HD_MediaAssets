using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Models;
using HD.Station.Metadata.V2;
using HD.Station.HumanResource;
using Microsoft.Extensions.Primitives;
using HD.Station.Security.Data;
using HD.Station.Security;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.Metadata
{
    public class FilterGroupsFieldProvider : FieldProvider<AdvanceFilterModel>
    {
        private readonly ISecurityGroupStore<Groups, Users, Roles> _groupStore;
        private readonly IResourceAuthorizationService _resourceAuthorization;

        public FilterGroupsFieldProvider(ISecurityGroupStore<Groups, Users, Roles> store,
            IResourceAuthorizationService resourceAuthorization)
        {
            _groupStore = store;
            _resourceAuthorization = resourceAuthorization;
        }

        public override string ReferencedFieldName => "ContentFilter.GroupIds";

        public override bool HasCustomValue => false;

        public override bool HasValueOptions => true;

        public override Task<StringValues> GetValueAsync(ClaimsPrincipal user, AdvanceFilterModel model, string culture)
            => throw new NotImplementedException();

        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, AdvanceFilterModel model, string culture, FormMode mode)
        {
            var departments = await _groupStore.Query()
                .AuthorizeAsync(_resourceAuthorization, ContentOperations.List).Result
                .Where(g => !g.Disabled)
                .Where(g => g.OULevel == 2)
                .OrderBy(g => g.Name).ToListAsync();
            return departments
                .Select(a => new ValueOption { Value = a.Id.ToString(), Text = a.Name }).ToList();

        }

        public override Task SetValueAsync(ClaimsPrincipal user, AdvanceFilterModel model, StringValues value, string culture, FormMode mode)
            => throw new NotImplementedException();

    }
}
