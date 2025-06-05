using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using HD.Workflow;
using HD.Workflow.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Security.Claims;
using HD.Station.Contents.Stores;
using Microsoft.Extensions.Logging;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Station.HumanResource;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Contents.Authorization
{
    /// <summary>
    /// Handle authorization for activity instance by external's ProgrameId
    /// </summary>
    public class GroupActivityInstanceAuthorizationHandler : BaseResourceAuthorizationHandler<WorkflowAuthorizationRequirement, ActivityAuthorizeModel>
    {
        public override string ClaimPrefix => HDClaimTypes.GroupClaimType;

        private ILogger _logger;
        private readonly IServiceProvider _serviceProvider;

        public GroupActivityInstanceAuthorizationHandler(
            IServiceProvider serviceProvider,
            ILogger<GroupActivityInstanceAuthorizationHandler> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        // operation values: WorkflowOperations.RequestPending, RequestProcessing, RequestResult
        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, WorkflowAuthorizationRequirement operation, ActivityAuthorizeModel resource)
        {
            if (resource.ExternalType != ExternalType.Content)
            {
                _logger.LogDebug("[GroupActivityAuthorize][{0}][{1}] Bypass because !ExternalType.Content", resource.ActivityKey, operation.Name);
                return true;
            }

            var authorize = resource.Options?.GetOptionAsString("OperationAuthorizationRequirement");
            if (claimsPrincipal.IsAdministrator())
            {
                _logger.LogDebug("[GroupActivityAuthorize][{0}][{1}] Is Administrator", resource.ActivityKey, operation.Name);
                return true;
            }
            // check authority if operation as same as OperationAuthorizationRequirement in activity parameters
            _logger.LogDebug("[GroupActivityAuthorize][{0}][{1}] authorize requirement: {2}", resource.ActivityKey, operation.Name, authorize);
            if (authorize != null && operation != null && authorize.ToLower() == operation.Name.ToLower())
            {
                var contentStore = _serviceProvider.GetRequiredService<IContentStore>();
                var contentOrganizationalUnitStore = _serviceProvider.GetRequiredService<IContentOrganizationalUnitStore>();
                var contentOptionsSnapshot = _serviceProvider.GetRequiredService<IOptionsSnapshot<ContentOptions>>();
                var contentOptions = contentOptionsSnapshot.Value;

                var activityOperation = new OperationAuthorizationRequirement
                {
                    Name = resource.ActivityKey
                };

                var claimType = await this.GetClaimTypeAsync(activityOperation); // hd:station:resource:programme#@activityKey

                var content = await contentStore.ReadByIdAsync(resource.ExternalId);
                if(content == null) { return true; }
                if (!content.IsLockedForRawIngest)
                {
                    if (string.Equals(content.CreatedUser?.ToLower(), claimsPrincipal.GetName(), StringComparison.OrdinalIgnoreCase)
                        && (
                            activityOperation.Name.ToLower().Contains("upload")
                            || activityOperation.Name.ToLower().Contains("ingest")
                            || activityOperation.Name.ToLower().Contains("export")
                        ))
                    {
                        _logger.LogDebug("[GroupActivityAuthorize][{0}][{1}] Is Author", resource.ActivityKey, operation.Name);
                        // Is Author
                        return true;
                    }
                }
                else
                {
                    if (activityOperation.Name.ToLower().Contains("ingest"))
                    {
                        claimType = await this.GetClaimTypeAsync(new OperationAuthorizationRequirement
                        {
                            Name = "AdminIngest"
                        });
                    }
                }
                var orgUnits = new List<Guid>();
                if (content.OUId.HasValue)
                {
                    orgUnits.Add(content.OUId.Value);
                }
                orgUnits.AddRange((await contentOrganizationalUnitStore.FindAllAsync(c => c.ContentId == content.Id)).Select(c => c.OrganizationalUnitId));
                if (!orgUnits.Any())
                {
                    return contentOptions?.SecurityOptions?.BypassContentWithoutOUId ?? false;
                }

                var claims = claimsPrincipal.FindAll(c => c.Type.Equals(claimType, StringComparison.OrdinalIgnoreCase));
                var (state, reports) = await GetGroupIdsIncludeChildsRecursiveAsync(claims);

                state.ThrowIfNotSuccess();

                var ids = reports.Select(r => r.Id);
                var allow = ids.Any(id => orgUnits.Contains(id));

                if (allow)
                {
                    _logger.LogDebug($"[GroupActivityAuthorize][{content.Code}] content with {operation.GetType().Name}.{operation.Name} operation allowed");
                }
                return allow;
            }
            _logger.LogDebug("[GroupActivityAuthorize][{0}][{1}] non authorize", resource.ActivityKey, operation.Name);
            return true;
        }

        public override Task<IQueryable<ActivityAuthorizeModel>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, WorkflowAuthorizationRequirement operation, IQueryable<ActivityAuthorizeModel> queryable)
        {
            throw new NotImplementedException();
        }

        private async Task<(OperationResult State, IEnumerable<IdReports> Values)> GetGroupIdsIncludeChildsRecursiveAsync(IEnumerable<Claim> claims)
        {
            var groupStore = _serviceProvider.GetRequiredService<ISecurityGroupStore<Groups, Users, Roles>>();
            var ids = claims.GetGuidValues();
            return await groupStore.GetGroupIdReportsAsync(ids.ToArray());
        }
    }
}
