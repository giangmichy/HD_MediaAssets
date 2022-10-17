using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HD.Station.Contents;
using HD.Station.Contents.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Logging;

namespace HD.Station.Security
{
    /// <summary>
    /// Handle authorization for activity instance by external's ProgrameId
    /// </summary>
    public class ProgrammeContentAuthorizationHandler : BaseResourceAuthorizationHandler<ContentOperationAuthorizationRequirement, Programme>
    {
        public override string ClaimPrefix => ProgrammeAuthorizationOptions.ProgrammeClaimPrefix;
        ILogger _logger;
        public ProgrammeContentAuthorizationHandler(ILogger<ProgrammeContentAuthorizationHandler> logger)
        {
            _logger = logger;
        }

        // operation values: WorkflowOperations.RequestPending, RequestProcessing, RequestResult
        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, ContentOperationAuthorizationRequirement operation, Programme content)
        {
            if (claimsPrincipal.IsInRole("god") || claimsPrincipal.IsInRole("administrators") || content == null) { return true; }

            //check authority if operation as same as OperationAuthorizationRequirement in activity parameters
            //NOTE: content.Id == Guid.Empty && operation.IsEquals(Operations.Create) is working
            _logger.LogDebug("[AuthorizeAsync] Operation: {0}; ProgramId: {1}", operation.Name, content.Id.ToString());

            var claimType = operation.IsEquals(PermissionRequirement.Allow) || operation.IsEquals(ContentOperations.Create)
                ? ClaimPrefix : await this.GetClaimTypeAsync(operation); // hd:station:resource:programme#@operation

            var claimValue = content.Id.ToString().ToLower();

            return claimsPrincipal.HasClaim(c => c.Type == claimType && c.Value.ToLower() == claimValue);
        }

        public override async Task<IQueryable<Programme>> HandleQueryableAuthorizeAsync(ClaimsPrincipal claimsPrincipal, IQueryable<Programme> queryable, IEnumerable<IAuthorizationRequirement> requirements)
        {
            _logger.LogDebug("[QueryAuthorize][Programme] User {0} IsGod: {1}; IsAdmin: {2}", claimsPrincipal.GetName(), claimsPrincipal.IsGod(), claimsPrincipal.IsAdministrator());
            if (claimsPrincipal.IsGod() || claimsPrincipal.IsAdministrator()) { return queryable; }

            var ids = new List<Guid>();
            var any = true;
            var ownerCheck = false;
            var user = claimsPrincipal.GetName();
            foreach (var operation in requirements.OfType<OperationAuthorizationRequirement>())
            {
                any = false;
                if (operation.IsEquals(PermissionRequirement.Allow)
                    || operation.IsEquals(Operations.Read)
                    || operation.IsEquals(ContentOperations.Read) || operation.IsEquals(ContentOperations.List))
                {
                    ids.AddRange(claimsPrincipal.FindAll(c => c.Type.StartsWith(ClaimPrefix)).GetGuidValues());
                    ownerCheck = true;
                    _logger.LogDebug("[QueryAuthorize][Programme] User {0} {1} and OwnerCheck Operation: {2}", claimsPrincipal.GetName(), ClaimPrefix, operation.Name);
                }
                else if (operation.IsEquals(ContentOperations.Create))
                {
                    ids.AddRange(claimsPrincipal.FindAll(ClaimPrefix).GetGuidValues());
                    _logger.LogDebug("[QueryAuthorize][Programme] User {0} {1} Operation: {2}", claimsPrincipal.GetName(), ClaimPrefix, operation.Name);
                }
                else
                {
                    var claimType = await this.GetClaimTypeAsync(operation); // hd:station:resource:programme#@operation
                    ids.AddRange(claimsPrincipal.FindAll(claimType).GetGuidValues());
                    _logger.LogDebug("[QueryAuthorize][Programme] User {0} {1} Operation: {2}", claimsPrincipal.GetName(), claimType, operation.Name);
                }
            }
            _logger.LogDebug("[QueryAuthorize][Programme] User {0} distincted programme count: {1}", claimsPrincipal.GetName(), ids.Distinct().Count());
            return queryable.Where(c => any || ids.Distinct().Contains(c.Id) || (ownerCheck && c.CreatedUser == user));
        }

        public override async Task<IQueryable<Programme>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, ContentOperationAuthorizationRequirement operation, IQueryable<Programme> queryable)
        {
            throw new NotImplementedException();
        }

        //private Task<string> GetClaimTypeAsync(OperationAuthorizationRequirement operation)
        //{
        //    return Task.FromResult($"{ClaimPrefix}#{operation.Name}Content".ToLower());
        //}
    }
}
