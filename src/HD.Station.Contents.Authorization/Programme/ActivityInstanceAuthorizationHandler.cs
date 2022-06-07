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
using Microsoft.Extensions.DependencyInjection;

namespace HD.Station.Security
{
    /// <summary>
    /// Handle authorization for activity instance by external's ProgrameId
    /// </summary>
    public class ActivityInstanceAuthorizationHandler : BaseResourceAuthorizationHandler<WorkflowAuthorizationRequirement, ActivityAuthorizeModel>        
    {
        public override string ClaimPrefix => ProgrammeAuthorizationOptions.ProgrammeClaimPrefix;

        private readonly ILogger _logger;
        private readonly IServiceProvider _serviceProvider;

        public ActivityInstanceAuthorizationHandler(IServiceProvider serviceProvider, ILogger<ActivityInstanceAuthorizationHandler> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        // operation values: WorkflowOperations.RequestPending, RequestProcessing, RequestResult
        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, WorkflowAuthorizationRequirement operation, ActivityAuthorizeModel resource)
        {
            if (resource.ExternalType != ExternalType.Content)
            {
                _logger.LogDebug("[ProgActivityAuthorize][{0}][{1}] Bypass because !ExternalType.Content", resource.ActivityKey, operation.Name);
                return true;
            }
            var authorize = resource.Options?.GetOptionAsString("OperationAuthorizationRequirement");
            if (claimsPrincipal.IsAdministrator()) {
                _logger.LogDebug("[ProgActivityAuthorize][{0}][{1}] Is Administrator", resource.ActivityKey, operation.Name);
                return true; }
            // check authority if operation as same as OperationAuthorizationRequirement in activity parameters
            _logger.LogDebug("[ProgActivityAuthorize][{0}][{1}] authorize requirement: {2}", resource.ActivityKey, operation.Name, authorize);
            if (authorize != null && operation != null && authorize.ToLower() == operation.Name.ToLower()) 
            {
                var contentStore = _serviceProvider.GetRequiredService<IContentStore>();
                var activityOperation = new OperationAuthorizationRequirement
                {
                    Name = resource.ActivityKey
                };

                var claimType = await this.GetClaimTypeAsync(activityOperation); // hd:station:resource:programme#@activityKey

                
                var content = await contentStore.GetByIdAsync(resource.ExternalId);
                if(content != null)
                {
                    if (string.Equals(content.CreatedUser?.ToLower(), claimsPrincipal.GetName(), StringComparison.OrdinalIgnoreCase)
                    && (
                        activityOperation.Name.ToLower().Contains("upload")
                        || activityOperation.Name.ToLower().Contains("ingest")
                        || activityOperation.Name.ToLower().Contains("export")
                    ))
                    {
                        _logger.LogDebug("[ProgActivityAuthorize][{0}][{1}] Is Author", resource.ActivityKey, operation.Name);
                        // Is Author
                        return true;
                    }
                    var claimValue = content.ProgrammeId.ToString().ToLower();

                    var authorized = claimsPrincipal.HasClaim(c => c.Type == claimType && c.Value.ToLower() == claimValue);
                    _logger.LogDebug("[ProgActivityAuthorize][{0}][{1}] Check claim type: {2}, value: {3}, authorized: {4}", resource.ActivityKey, operation.Name, claimType, claimValue, authorized);
                    return authorized;
                }
                _logger.LogDebug("[ProgActivityAuthorize][{0}][{1}] Content is null", resource.ActivityKey, operation.Name);

            }
            _logger.LogDebug("[ProgActivityAuthorize][{0}][{1}] non authorize", resource.ActivityKey, operation.Name);
            return true;
        }

        public override Task<IQueryable<ActivityAuthorizeModel>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, WorkflowAuthorizationRequirement operation, IQueryable<ActivityAuthorizeModel> queryable)
        {
            throw new NotImplementedException();
        }


        //protected new async Task HandleRequirementAsync(AuthorizationHandlerContext context, WorkflowAuthorizationRequirement requirement, ActivityAuthorizeModel resource) {
        //    var authorized = await AuthorizeAsync(context.User, requirement, resource);
        //    if (!authorized) {
        //        context.Fail();
        //    }
        //}
    }
}
