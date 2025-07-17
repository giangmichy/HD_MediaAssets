using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.HumanResource;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Workflow;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HD.Station.Contents.Authorization
{
    public class GroupContentAuthorizationHandler : BaseResourceAuthorizationHandler<OperationAuthorizationRequirement, Content>
    {
        public override string ClaimPrefix => HDClaimTypes.GroupClaimType;
        private IContentOrganizationalUnitStore _contentOrganizationalUnitStore;
        public ISecurityGroupStore<Groups, Users, Roles> GroupStore { get; set; }
        private ILogger _logger;
        private ContentApprovalChecker _checker;
        private IStringLocalizer _s;

        public GroupContentAuthorizationHandler(IContentOrganizationalUnitStore contentOrganizationalUnitStore,
            ISecurityGroupStore<Groups, Users, Roles> groupStore,
            ILogger<GroupContentAuthorizationHandler> logger,
            ContentApprovalChecker checker,
            IStringLocalizer<GroupContentAuthorizationHandler> localizer
            )
        {
            _contentOrganizationalUnitStore = contentOrganizationalUnitStore;
            GroupStore = groupStore;
            _logger = logger;
            _checker = checker;
            _s = localizer;
        }


        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, OperationAuthorizationRequirement operation, Content content)
        {
            if (claimsPrincipal.IsAdministrator() || content == null)
            {
                _logger.LogDebug($"[Content][Authorize][Group] content is null or user is in administrators role");
                return true;
            }
            var operationType = operation.GetType();
            var handleTypes = new Type[] { typeof(PermissionRequirement), typeof(ContentOperationAuthorizationRequirement), typeof(WorkflowAuthorizationRequirement) };
            if (!handleTypes.Contains(operationType)) // check if operation is in supported requirement types
            {
                _logger.LogDebug($"[Content][Authorize][Group] operation type {operation.GetType().Name} does not supported");
                return true;
            }

            if (content.Id == Guid.Empty && operation.IsEquals(ContentOperations.Create))
            {
                return true;
            }
            else
            {
                //Temporary disable
                //if (operation.IsEquals(ContentOperations.Update) && content.IsLockedForEditing)
                //{
                //    var adminUpdateClaimType = ContentOperations.AdminUpdate.GetClaimType(ClaimPrefix);
                //    var hasAdminUpdateClaim = claimsPrincipal.HasClaim(adminUpdateClaimType, content.ProgrammeId.ToString().ToLower());
                //    _logger.LogDebug($"[Content][Authorize][Update][{content.Code}][IsLockedForEditing] = {content.IsLockedForEditing} && AdminUpdate = {hasAdminUpdateClaim}");
                //    if (!hasAdminUpdateClaim)
                //    {
                //        Message = "Content was locked and need group Administrator permission to edit/unlock.";
                //    }
                //    return hasAdminUpdateClaim;
                //}
                var isApproved = operation.IsEquals(ContentOperations.Delete) && await _checker.AnyApprovedAsync(content.Id);

                if (string.Equals(content.CreatedUser?.ToLower(), claimsPrincipal.GetName(), StringComparison.OrdinalIgnoreCase))
                {
                    // Is Author
                    if (
                        (operation.IsEquals(ContentOperations.Delete) && !isApproved) || operation.IsEquals(ContentOperations.Update)
                        || operation.IsEquals(ContentOperations.Read) || operation.IsEquals(PermissionRequirement.Allow) || operation.IsEquals(ContentOperations.Download)
                        || operation.IsEquals(ContentOperations.Archiving)
                        || operation.Name.ToLower().Contains("upload")
                        || operation.Name.ToLower().Contains("ingest")
                        || operation.Name.ToLower().Contains("export")
                    )
                    {
                        _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] author detected");
                        if (operation.IsEquals(ContentOperations.Delete))
                        {
                            _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] not approved");
                        }
                        return true;
                    }
                }
                if (!content.OUId.HasValue)
                {
                    _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] content OUId not has value");
                    return true;
                }
                var orgUnits = new List<Guid> {
                    content.OUId.Value
                };
                orgUnits.AddRange((await _contentOrganizationalUnitStore.FindAllAsync(c => c.ContentId == content.Id)).Select(c => c.OrganizationalUnitId));

                IEnumerable<Claim> claims = new List<Claim>();

                if (operation.IsEquals(ContentOperations.List))
                {
                    if (Guid.TryParse(claimsPrincipal.GetManagedOUId(), out Guid managedOUId) && orgUnits.Contains(managedOUId))
                    {
                        _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] content in same managed group allow List operation by default");
                        return true;
                    }
                    _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] List operation will be allowed by any group assigned (exclude Permssions.Allow or GroupUsers)");

                    // only claim type equal ClaimPrefix will be reject. (Permissions.Allow)
                    claims = claimsPrincipal.FindAll(c => c.Type.StartsWith(ClaimPrefix, StringComparison.OrdinalIgnoreCase)
                        && !c.Type.Equals(ClaimPrefix, StringComparison.OrdinalIgnoreCase)
                        && !c.Type.Contains("#payment", StringComparison.OrdinalIgnoreCase)
                        )
                        ;

                }
                else if (operation.IsEquals(ContentOperations.Read))
                {
                    // only claim type equal ClaimPrefix and List operation's claim type will be reject. (Permissions.Allow, ContentOperations.List)
                    claims = claimsPrincipal.FindAll(c => c.Type.StartsWith(ClaimPrefix, StringComparison.OrdinalIgnoreCase)
                        && !c.Type.Equals(ClaimPrefix, StringComparison.OrdinalIgnoreCase)
                        && !c.Type.Equals(ContentOperations.List.GetClaimType(ClaimPrefix), StringComparison.OrdinalIgnoreCase)
                        && !c.Type.Contains("#payment", StringComparison.OrdinalIgnoreCase));

                    _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] Read operation will be allowed by any group assigned exclude Permssions.Allow, ContentOperations.List or GroupUsers");
                }else if (operation.IsEquals(ContentOperations.Delete))
                {
                    var claimType = ContentOperations.Delete.GetClaimType(ClaimPrefix);
                    var adminDelClaimType = ContentOperations.AdminDelete.GetClaimType(ClaimPrefix);
                    _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] Check by {claimType} claim type for Delete operation");
                    claims = claimsPrincipal.FindAll(c => (c.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase) && !isApproved)
                    || c.Type.Equals(adminDelClaimType, StringComparison.OrdinalIgnoreCase));
                }
                else
                {
                    var claimType = operation.GetClaimType(ClaimPrefix);
                    _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] Default check by Operation's claim type {claimType}");
                    claims = claimsPrincipal.FindAll(c => c.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase));
                }

                // get groups and children groups recursive
                var (state, reports) = await GetGroupIdsIncludeChildsRecursiveAsync(claims);

                state.ThrowIfNotSuccess();

                var ids = reports.Select(r => r.Id);
                var allow = ids.Any(id => orgUnits.Contains(id));

                if (allow)
                {
                    _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] content with {operation.GetType().Name}.{operation.Name} operation allowed");
                }
                else if(operation.IsEquals(ContentOperations.Delete))
                {
                    if (isApproved)
                    {
                        Message = _s["Content was approved and need group Administrator permission to delete."];
                        _logger.LogDebug($"[Content][Authorize][Group][{content.Code}] content with {operation.GetType().Name}.{operation.Name} {Message}");
                    }
                }

                return allow;
            }
        }

        private async Task<(OperationResult State, IEnumerable<IdReports> Values)> GetGroupIdsIncludeChildsRecursiveAsync(IEnumerable<Claim> claims)
        {
            var ids = claims.GetGuidValues();
            return await GroupStore.GetGroupIdReportsAsync(ids.ToArray());
        }

        public override async Task<IQueryable<Content>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, OperationAuthorizationRequirement operation, IQueryable<Content> queryable)
        {

            if (claimsPrincipal.IsInRole("god") || claimsPrincipal.IsAdministrator()) { return queryable; }
            var operationType = operation.GetType();
            var handleTypes = new Type[] { typeof(PermissionRequirement), typeof(ContentOperationAuthorizationRequirement), typeof(WorkflowAuthorizationRequirement) };
            if (!handleTypes.Contains(operationType)) // check if operation is in supported requirement types
            {
                return queryable;
            }

            var checkAuthor = operation.IsEquals(ContentOperations.Delete) || operation.IsEquals(ContentOperations.Update)
                    || operation.IsEquals(ContentOperations.Read) || operation.IsEquals(PermissionRequirement.Allow)
                    || operation.IsEquals(ContentOperations.Archiving)
                    || operation.Name.Contains("upload") || operation.Name.Contains("ingest");

            IEnumerable<Claim> claims;
            if (operation.IsEquals(PermissionRequirement.Allow) || operation.IsEquals(ContentOperations.Read) || operation.IsEquals(ContentOperations.List))
            {
                // find all claims start with  hd:station:resource:programme
                claims = claimsPrincipal.FindAll(c => c.Type.StartsWith(ClaimPrefix) && c.Type != ClaimPrefix && !c.Type.Contains("#payment", StringComparison.OrdinalIgnoreCase));
            }else if (operation.IsEquals(ContentOperations.Delete))
            {
                var claimType = ContentOperations.Delete.GetClaimType(ClaimPrefix);
                var adminDelClaimType = ContentOperations.AdminDelete.GetClaimType(ClaimPrefix);
                claims = claimsPrincipal.FindAll(c => c.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase)
                    || c.Type.Equals(adminDelClaimType, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                var claimType = await this.GetClaimTypeAsync(operation); // hd:station:resource:programme#@activityKey
                claims = claimsPrincipal.FindAll(claimType);
            }

            var (state, reports) = await GetGroupIdsIncludeChildsRecursiveAsync(claims);
            state.ThrowIfNotSuccess();

            var ids = reports.Select(r => r.Id);

            return queryable.Where(c => !c.OUId.HasValue || ids.Contains(c.OUId.Value) || (checkAuthor && c.CreatedUser == claimsPrincipal.GetName()));

        }

    }
}
