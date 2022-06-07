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
using Microsoft.Extensions.Logging;

namespace HD.Station.Security
{
    public class ContentWorkflowAuthorizationHandler : BaseResourceAuthorizationHandler<WorkflowAuthorizationRequirement, Content>
    {
        public override string ClaimPrefix => ProgrammeAuthorizationOptions.ProgrammeClaimPrefix;
        IResourceClaimsManager<Users> _programmeClaimsManager;
        ILogger _logger;

        public ContentWorkflowAuthorizationHandler(IServiceProvider serviceProvider, ILogger<ContentWorkflowAuthorizationHandler> logger)
        {
            _programmeClaimsManager = serviceProvider.GetService<ProgrammeClaimsManager>();
            _logger = logger;
        }

        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, WorkflowAuthorizationRequirement operation, Content content)
        {
            if (claimsPrincipal.IsAdministrator() || content == null)
            {
                _logger.LogDebug($"[Content][WfAuthorize][Prog] content is null or user is in administrators role");
                return true;
            }
            if (string.Equals(content.CreatedUser?.ToLower(), claimsPrincipal.GetName(), StringComparison.OrdinalIgnoreCase)
               && (
                   operation.Name.ToLower().Contains("upload")
                   || operation.Name.ToLower().Contains("ingest")
                   || operation.Name.ToLower().Contains("export")
               ))
            {
                // Is Author
                _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] {operation.GetType().Name}.{operation.Name} author allowed");
                return true;
            }

            var claimType = await this.GetClaimTypeAsync(operation); // hd:station:resource:programme#@activityKey

            var claimValue = content.ProgrammeId.ToString().ToLower();
            var allow = claimsPrincipal.HasClaim(c => c.Type == claimType && c.Value.ToLower() == claimValue);
           
            _logger.LogDebug($"[Content][Authorize][Prog][{content.Code}] content with {operation.GetType().Name}.{operation.Name} allow {allow}");
            return allow;
        }

        public override Task<IQueryable<Content>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, WorkflowAuthorizationRequirement operation, IQueryable<Content> queryable)
        {
            throw new NotImplementedException();
        }

        public override async Task<IEnumerable<Users>> GetUsersAsync(WorkflowAuthorizationRequirement operation, Content content)
        {

            var claimType = await this.GetClaimTypeAsync(operation); // hd:station:resource:programme#@activityKey

            var claimValue = content.ProgrammeId.ToString().ToLower();
            var claim = new Claim(claimType, claimValue);
            var users = await _programmeClaimsManager.GetTargetsByClaimAsync(claim, default(Users));

            try
            {
                _logger.LogDebug($"[ContentProgrammeWorkflowAuthorization][GetUsers][{operation.Name}][{content.Code}] {string.Join(",", users.Select(u => u.UserName))}");
            }
            catch (Exception) { }

            return users;
        }
        
    }
}
