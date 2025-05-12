using HD.Station;
using HD.Station.Contents.Stores;
using HD.Workflow.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Workflow.Extensions.Notification
{
    public class WorkflowStateChangeHandler : NotificationHandler<WorkflowNotification, WorkflowActivityInstance>
    {
        private ILogger _logger;
        private IContentLogStore _contentLogStore;
        private IContentStore _contentStore;
        public WorkflowStateChangeHandler(ILogger<WorkflowStateChangeHandler> logger, IContentLogStore contentLogStore, IContentStore contentStore)
            : base(logger)
        {
            _logger = logger;
            _contentLogStore = contentLogStore;
            _contentStore = contentStore;
        }
        protected async override Task<OperationResult> HandleNoticeAsync(NotificationContext context, WorkflowNotification notificationEvent, WorkflowActivityInstance resource)
        {
            try
            {
                var contentId = resource.Parameters.GetOption<Guid>("$ExternalId");
                var updateContentState = resource.Parameters.GetOption<bool>("UpdateContentStates");
                if (updateContentState)
                {
                    //var shortName = taskSender.GetOptionAsString("ShortName");
                    //var displayName = taskSender.Description;
                    var key = resource.Parameters.GetOptionAsString("_ActivityKey");
                    if (!string.IsNullOrEmpty(key))
                    {
                        var state = await _contentStore.UpdatePropertiesAsync(contentId,
                            new Dictionary<string, object> { { key, resource.State.StringValue() } });
                    }
                    else
                    {
                        _logger.LogDebug("[WorkflowStateChange][UpdateContentState] key was not found in task options");
                    }
                }
                else
                {
                    _logger.LogDebug("[WorkflowStateChange][UpdateContentState] Not configured for update content states");
                }
                var logging = resource.Parameters.GetOption<IEnumerable<TaskState>>("Logging");
                if (logging != null && logging.Any())
                {
                    _logger.LogInformation($"[WorkflowStateChange] Logging on {JsonConvert.SerializeObject(logging)}");
                    if (logging.Contains(resource.State))
                    {
                        var content = await _contentStore.ReadByIdAsync(contentId);
                        var key = resource.Parameters.GetOptionAsString("_ActivityKey");
                        await _contentLogStore.AddAsync(new HD.Station.Contents.Data.ContentLog
                        {
                            ContentId = contentId,
                            Name = resource.ActivityDescription ?? (resource.ActivityName ?? ""),
                            Description = $"{resource.StateName} - {resource.Note ?? ""}",
                            User = resource.Parameters.GetOption<string>("$User") ?? resource.UserName,
                            CreatedDate = (resource.ActivityId == Guid.Parse("fd497cf4-b1c0-e711-8458-00155d0a2e00") || key == "start") //node start
                            ? content?.CreatedDate ?? resource.CreatedAt :  resource.CreatedAt
                        });
                    }
                }
                else
                {
                    _logger.LogDebug("[WorkflowStateChange] Not configured for logging");
                }
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                _logger.LogError($"[WorkflowStateChange] {ex.Message} {ex.StackTrace}");
                return OperationResult.Failed(ex);
            }
        }
    }
}
