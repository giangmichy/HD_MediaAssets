using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Workflow.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Workflow.Extensions.Notification
{
    public class WorkflowNotificationHelper
    {
        private readonly IWorkflowService _workflowService;
        private readonly IContentApprovalStore _approvalStore;
        private readonly IUserStore _userStore;
        private readonly IResourceAuthorizationService _authorizationService;
        private readonly ILogger<WorkflowNotificationHelper> _logger;

        public WorkflowNotificationHelper(
            IWorkflowService workflowService,
            IContentApprovalStore approvalStore,
            IUserStore userStore,
            IResourceAuthorizationService authorizationService,
            ILogger<WorkflowNotificationHelper> logger)
        {
            _workflowService = workflowService;
            _approvalStore = approvalStore;
            _userStore = userStore;
            _authorizationService = authorizationService;
            _logger = logger;
        }

        public async Task<IEnumerable<Users>> GetUsersApprovedContentOrShouldApproveContentAsync(
            Content content, Guid diagramId,
            List<Guid> providers)
        {
            var (state, activities) = await _workflowService.GetActivitiesAsync(diagramId, providers, new List<Guid>(), true);
            if (!state.Succeeded)
            {
                _logger.LogError("[WorkflowNotificationHelper][GetActivities] {0} {1} {2}", content.Code, diagramId, state.ToString());
                throw new InvalidOperationException($"GetActivities failed: {state.ToString()}");
            }
            if (activities.Count() == 0)
            {
                if (_logger.IsEnabled(LogLevel.Debug))
                {
                    _logger.LogDebug("[WorkflowNotificationHelper][GetActivities] {0} {1} no activities", content.Code, diagramId);
                }
                return new List<Users>();
            }
            var activityIds = activities.Select(n => n.ActivityId).ToArray() ?? Array.Empty<Guid>();
            var approvedUsers = await _approvalStore.Query()
                .Where(a => a.ContentId == content.Id
                    && (a.State == TaskState.Succeeded || a.State == TaskState.Failed)
                    && activityIds.Contains(a.ActivityId!.Value))
                .Select(c => c.CreatedUser)
                .ToListAsync();

            if (approvedUsers.Count > 0)
            {
                if (_logger.IsEnabled(LogLevel.Debug))
                {
                    _logger.LogDebug("[WorkflowNotificationHelper][ApprovedUsers] {0} {1}", content.Code, string.Join(",", approvedUsers));
                }
                return await _userStore.Query()
                .Where(u => approvedUsers.Contains(u.UserName))
                .ToListAsync();
            }
            else if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("[WorkflowNotificationHelper][ApprovedUsers] {0} found 0 approved users", content.Code);
            }

            var users = new List<Users>();
            foreach (var activity in activities)
            {
                var tmp = await GetUsersShouldApproveContentAsync(content, activity.Parameters.GetOption<string>("_ActivityKey"));
                if (_logger.IsEnabled(LogLevel.Debug))
                {
                    _logger.LogDebug("[WorkflowNotificationHelper][ShouldApproveUsers] {0} {1} found {2} users", content.Code, activity.ActivityName, tmp.Count());
                }
                if (tmp.Count() > 0)
                {
                    users.AddRange(tmp);
                }
            }
            return users;
        }

        public async Task<IEnumerable<Users>> GetUsersShouldApproveContentAsync(Content content, string activityKey)
        {
            var operation = new WorkflowAuthorizationRequirement
            {
                Name = activityKey
            };
            var users = await _authorizationService.GetUsersAsync(operation, content);
            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("[WorkflowNotificationHelper][AuthorizedUsers] {0} {1}", operation.Name, JsonConvert.SerializeObject(users.ToDictionary(u => u.UserName, u => u.Email)));

            }
            return users;
        }
    }
}
