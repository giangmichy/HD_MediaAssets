using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.HumanResource;
using HD.Station.Security.Data;
using HD.Station.Security;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System.Security.Claims;

namespace HD.Station.Contents.Authorization
{
    public class ContentsGroupAuthorizationHandler : BaseResourceAuthorizationHandler<ContentOperationAuthorizationRequirement, Groups>
    {
        public override string ClaimPrefix => HDClaimTypes.GroupClaimType;
        ISecurityGroupStore<Groups, Users, Roles> GroupStore { get; set; }


        public ContentsGroupAuthorizationHandler(
            IServiceProvider serviceProvider,
            ISecurityGroupStore<Groups, Users, Roles> groupStore
            )
        {
            GroupStore = groupStore;
        }

        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, ContentOperationAuthorizationRequirement operation, Groups resource)
        {
            if (claimsPrincipal.IsInRole("god") || claimsPrincipal.IsInRole("administrators")) return true;

            var claimType = HDClaimTypes.GroupClaimType;
            if (operation != null && !PermissionRequirement.Allow.Equals(operation))
            {
                claimType = PermissionRequirement.Assignment.GetClaimType(HDClaimTypes.GroupClaimType);
            }

            var claims = claimsPrincipal.FindAll(claimType);

            var (state, reports) = await GetGroupIdsIncludeChildsRecursiveAsync(claims);

            state.ThrowIfNotSuccess();

            return reports.Any(r => r.Id == resource.Id || (resource.Id == Guid.Empty && r.Id == resource.ParentId));
        }
        public override async Task<IQueryable<Groups>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, ContentOperationAuthorizationRequirement operation, IQueryable<Groups> queryable)
        {
            if (claimsPrincipal.IsInRole("god") || claimsPrincipal.IsInRole("administrators")) return queryable;

            var claimType = HDClaimTypes.GroupClaimType;
            var claims = claimsPrincipal.FindAll(claimType);
            if (operation != null)
            {
                if (new OperationAuthorizationRequirement { Name = "ListContent" }.IsEquals(operation))
                {
                    var oReadClaims = claimsPrincipal.FindAll(c => c.Type.StartsWith(ClaimPrefix, StringComparison.OrdinalIgnoreCase)
                            && !c.Type.Equals(ClaimPrefix, StringComparison.OrdinalIgnoreCase)
                            && !c.Type.Contains("#payment", StringComparison.OrdinalIgnoreCase));
                    claims = claims.Concat(oReadClaims);
                }
                else
                {
                    claimType = await this.GetClaimTypeAsync(operation);
                    var oReadClaims = claimsPrincipal.FindAll(c => c.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase));
                      claims = claims.Concat(oReadClaims);
                }
            }

            var (state, reports) = await GetGroupIdsIncludeChildsRecursiveAsync(claims);

            state.ThrowIfNotSuccess();
            var ids = reports.Select(r => r.Id);
            return queryable.Where(g => ids.Contains(g.Id));
        }

        private async Task<(OperationResult State, IEnumerable<IdReports> Values)> GetGroupIdsIncludeChildsRecursiveAsync(IEnumerable<Claim> claims)
        {
            var ids = claims.GetGuidValues();
            return await GroupStore.GetGroupIdReportsAsync(ids.ToArray());
        }
    }
}
