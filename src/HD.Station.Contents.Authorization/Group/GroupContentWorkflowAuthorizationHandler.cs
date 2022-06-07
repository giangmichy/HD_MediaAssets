using HD.Station.Contents;
using HD.Station.Contents.Data;
using HD.Station.Security.Data;
using HD.Workflow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authorization;
using HD.Station.Contents.Authorization;
using Microsoft.Extensions.Logging;
using HD.Station.HumanResource;

namespace HD.Station.Security
{
    public class GroupContentWorkflowAuthorizationHandler : BaseResourceAuthorizationHandler<WorkflowAuthorizationRequirement, Content>
    {
        public override string ClaimPrefix => HDClaimTypes.GroupClaimType;

        private IResourceClaimsManager<Users> _groupClaimsManager;
        private ISecurityGroupStore<Groups, Users, Roles> _groupStore;
        private ILogger _logger;

        public GroupContentWorkflowAuthorizationHandler(IServiceProvider serviceProvider, ILogger<GroupContentWorkflowAuthorizationHandler> logger
            , ISecurityGroupStore<Groups, Users, Roles> groupStore)
        {
            _groupClaimsManager = serviceProvider.GetService<GroupClaimsManager>();
            _logger = logger;
            _groupStore = groupStore;
        }

        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, WorkflowAuthorizationRequirement operation, Content content)
        {
            // handled in GroupContentAuthorizationHandler
            return true;
        }

        public override Task<IQueryable<Content>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, WorkflowAuthorizationRequirement operation, IQueryable<Content> queryable)
        {
            throw new NotImplementedException();
        }

        public override async Task<IEnumerable<Users>> GetUsersAsync(WorkflowAuthorizationRequirement operation, Content content)
        {

            var claimType = await this.GetClaimTypeAsync(operation); // hd:station:resource:programme#@activityKey

            var claimValue = content.OUId?.ToString()?.ToLower();
            if (string.IsNullOrEmpty(claimValue))
            {
                throw new ArgumentNullException(nameof(content.OUId));
            }
            var claim = new Claim(claimType, claimValue);
            var users = await _groupClaimsManager.GetTargetsByClaimAsync(claim, default(Users));
            try
            {
                _logger.LogDebug($"[ContentGroupWorkflowAuthorization][GetUsers][{operation.Name}][{content.Code}] {string.Join(",", users.Select(u => u.UserName))}");
            }
            catch (Exception) { }
            return users;
        }
        
    }
}
