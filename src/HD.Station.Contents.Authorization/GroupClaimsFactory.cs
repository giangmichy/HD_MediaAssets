using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.HumanResource;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Station.Security.Extensions.Group;
using Microsoft.Extensions.Options;

namespace HD.Station.Contents.Authorization
{
    public class GroupClaimsFactory: IResourceClaimsFactory<Users>
    {
        public Priority Priority => Priority.High;
        private ISecurityGroupStore<Groups, Users, Roles> _groupStore;
        private GroupSecurityOptions _groupSecurityOptions;
        public GroupClaimsFactory(ISecurityGroupStore<Groups, Users, Roles> groupStore, IOptions<GroupSecurityOptions> groupSecurityOptionsAccessor) {
            _groupStore = groupStore;
            _groupSecurityOptions = groupSecurityOptionsAccessor.Value;
        }

        public async Task<IEnumerable<Claim>> GenerateClaimsAsync(Users user, List<Claim> claims)
        {
            var myClaims = new List<Claim>();
            if (_groupStore != null && !_groupSecurityOptions.InheritedParentGroupsPermissions) // only use child groups if user not inherited claims from groups
            {
                var groupClaims = claims.Where(c => c.Type.StartsWith(HDClaimTypes.GroupClaimType)).GroupBy(c=>c.Type);
                foreach (var g in groupClaims)
                {
                    var groupIds = g.GetGuidValues();

                }

            }
            return myClaims;
        }
    }
}
