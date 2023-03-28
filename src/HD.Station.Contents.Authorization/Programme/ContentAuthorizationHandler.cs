using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using HD.Workflow;
using System.Threading.Tasks;
using System.Linq;
using System.Security.Claims;
using HD.Station.Contents.Data;
using Microsoft.Extensions.Logging;
using HD.Station.Contents;
using HD.Station.Contents.Stores;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using HD.Station.Contents.Authorization;

namespace HD.Station.Security
{
    /// <summary>
    /// Handle authorization for activity instance by external's ProgrameId
    /// </summary>
    public class ContentAuthorizationHandler : BaseResourceAuthorizationHandler<OperationAuthorizationRequirement, Content>
    {
        public override string ClaimPrefix => ProgrammeAuthorizationOptions.ProgrammeClaimPrefix;

        private ILogger _logger;

        private IStringLocalizer _s;
        private ContentApprovalChecker _checker;


        public ContentAuthorizationHandler(ILogger<ContentAuthorizationHandler> logger, ContentApprovalChecker checker, IStringLocalizer<ContentAuthorizationHandler> localizer)
        {
            _logger = logger;
            _checker = checker;
            _s = localizer;
        }

        // operation values: WorkflowOperations.RequestPending, RequestProcessing, RequestResult
        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, OperationAuthorizationRequirement operation, Content content)
        {
            if (claimsPrincipal.IsAdministrator() || content == null || content.ProgrammeId == Guid.Empty) { return true; }

            var operationType = operation.GetType();
            var handleTypes = new Type[] { typeof(PermissionRequirement), typeof(ContentOperationAuthorizationRequirement) };
            if (!handleTypes.Contains(operationType)) // check if operation is in supported requirement types
            {
                _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] {operation.GetType().Name}.{operation.Name} not supported");
                return true;
            }

            if (content.Id == Guid.Empty && operation.IsEquals(ContentOperations.Create))
            {
                _logger.LogDebug("[AuthorizeAsync] Handle Create");
                var claimType = ClaimPrefix;

                var claimValue = content.ProgrammeId.ToString().ToLower();

                return claimsPrincipal.HasClaim(c => c.Type == claimType && c.Value.ToLower() == claimValue);
            }
            else
            {
                if (operation.IsEquals(ContentOperations.Update) && content.IsLockedForEditing)
                {
                    var adminUpdateClaimType = ContentOperations.AdminUpdate.GetClaimType(ClaimPrefix);
                    var hasAdminUpdateClaim = claimsPrincipal.HasClaim(adminUpdateClaimType, content.ProgrammeId.ToString().ToLower());
                    _logger.LogDebug($"[Content][Authorize][Update][{content.Code}][IsLockedForEditing] = {content.IsLockedForEditing} && AdminUpdate = {hasAdminUpdateClaim}");
                    if (!hasAdminUpdateClaim)
                    {
                        Message = _s["Content was locked and need programme Administrator permission to edit/unlock."];
                    }
                    return hasAdminUpdateClaim;
                }

                if (string.Equals(content.CreatedUser?.ToLower(), claimsPrincipal.GetName(), StringComparison.OrdinalIgnoreCase))
                {
                    var isApproved = await _checker.AnyApprovedAsync(content.Id);
                    if ((
                    operation.IsEquals(ContentOperations.Update) || (operation.IsEquals(ContentOperations.Delete) && !isApproved)
                    || operation.IsEquals(ContentOperations.Read) || operation.IsEquals(PermissionRequirement.Allow)
                    || operation.IsEquals(ContentOperations.Archiving)
                    || operation.Name.ToLower().Contains("upload")
                    || (operation.Name.ToLower().Contains("ingest") && !content.IsLockedForRawIngest)
                    || operation.Name.ToLower().Contains("export")
                    ))
                    {
                        _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] {operation.GetType().Name}.{operation.Name} author allowed");
                        if (operation.IsEquals(ContentOperations.Delete))
                        {
                            _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] not approved");
                        }
                        // Is Author
                        return true;
                    }
                }

                if (operation.IsEquals(ContentOperations.List))
                {
                    var claimValue = content.ProgrammeId.ToString().ToLower();
                    var ok = claimsPrincipal.HasClaim(c => c.Type.StartsWith(ClaimPrefix, StringComparison.OrdinalIgnoreCase)
                    && c.Type != ClaimPrefix && c.Value.ToLower() == claimValue
                    );
                    _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] {operation.GetType().Name}.{operation.Name} allow: {ok}");
                    return ok;
                }
                else if (operation.IsEquals(ContentOperations.Read))
                {
                    var claimValue = content.ProgrammeId.ToString().ToLower();
                    var ok = claimsPrincipal.HasClaim(c => c.Type.StartsWith(ClaimPrefix, StringComparison.OrdinalIgnoreCase)
                    && c.Type != ClaimPrefix && c.Type != ContentOperations.List.GetClaimType(ClaimPrefix) && c.Value.ToLower() == claimValue
                    );
                    _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] {operation.GetType().Name}.{operation.Name} allow: {ok}");
                    return ok;
                }
                else if (operation.IsEquals(ContentOperations.Delete))
                {
                    // user can delete self content by default, or assigned programme by AdminDelete operation
                    var isApproved = await _checker.AnyApprovedAsync(content.Id);
                    var deleteClaimType = ContentOperations.Delete.GetClaimType(ClaimPrefix);
                    var adminDeleteClaimType = ContentOperations.AdminDelete.GetClaimType(ClaimPrefix);
                    var hasAdminDeleteClaim = claimsPrincipal.HasClaim(adminDeleteClaimType, content.ProgrammeId.ToString().ToLower());
                    var hasDeleteClaim = claimsPrincipal.HasClaim(deleteClaimType, content.ProgrammeId.ToString().ToLower());
                    var ok = hasAdminDeleteClaim
                        || (
                            !isApproved
                            && hasDeleteClaim
                        );
                    if (isApproved && !hasAdminDeleteClaim)
                    {
                        Message = _s["Content was approved and need programme Administrator permission to delete."];
                        _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] {operation.GetType().Name}.{operation.Name} {Message}");
                    }
                    else if (isApproved)
                    {
                        _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] {operation.GetType().Name}.{operation.Name} Has AdminDelete claim");
                    }
                    _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] {operation.GetType().Name}.{operation.Name} allow: {ok}");
                    return ok;
                }
                else
                {

                    var claimType = await this.GetClaimTypeAsync(operation); // hd:station:resource:programme#@operation

                    var claimValue = content.ProgrammeId.ToString().ToLower();
                    _logger.LogDebug("[AuthorizeAsync] claimType: {0}, claimValue: {1}", claimType, claimValue);
                    return claimsPrincipal.HasClaim(c => c.Type == claimType && c.Value.ToLower() == claimValue);
                }
            }

        }

        public override async Task<IQueryable<Content>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, OperationAuthorizationRequirement operation, IQueryable<Content> queryable)
        {
            if (claimsPrincipal.IsInRole("god") || claimsPrincipal.IsAdministrator()) { return queryable; }
            var operationType = operation.GetType();
            var handleTypes = new Type[] { typeof(PermissionRequirement), typeof(ContentOperationAuthorizationRequirement) };
            if (!handleTypes.Contains(operationType)) // check if operation is in supported requirement types
            {
                return queryable;
            }

            var checkAuthor = operation.IsEquals(ContentOperations.Update) || operation.IsEquals(ContentOperations.Delete)
                    || operation.IsEquals(ContentOperations.Read) || operation.IsEquals(PermissionRequirement.Allow)
                    || operation.IsEquals(ContentOperations.Archiving)
                    || operation.Name.Contains("upload") || operation.Name.Contains("ingest");

            IEnumerable<Guid> ids;

            if (operation.IsEquals(PermissionRequirement.Allow) || operation.IsEquals(ContentOperations.Read) || operation.IsEquals(ContentOperations.List))
            {
                // find all claims start with  hd:station:resource:programme
                ids = claimsPrincipal.FindAll(c => c.Type.StartsWith(ClaimPrefix) && c.Type != ClaimPrefix).GetGuidValues();
            }
            else if (operation.IsEquals(ContentOperations.Delete))
            {
                // user can delete self content by default, or assigned programme by AdminDelete operation
                ids = claimsPrincipal.FindAll(ContentOperations.AdminDelete.GetClaimType(ClaimPrefix)).GetGuidValues();
                var ids1 = claimsPrincipal.FindAll(ContentOperations.Delete.GetClaimType(ClaimPrefix)).GetGuidValues();
                return queryable.Where(c => ids.Contains(c.ProgrammeId) || (ids1.Contains(c.ProgrammeId) && c.CreatedUser == claimsPrincipal.GetName()));
            }
            else
            {
                var claimType = await this.GetClaimTypeAsync(operation); // hd:station:resource:programme#@activityKey
                ids = claimsPrincipal.FindAll(claimType).GetGuidValues();
            }

            return queryable.Where(c => ids.Contains(c.ProgrammeId) || (checkAuthor && c.CreatedUser == claimsPrincipal.GetName()));

        }
    }
}
