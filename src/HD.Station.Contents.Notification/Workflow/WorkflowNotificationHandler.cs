using System.Text.RegularExpressions;
using HD.Station;
using HD.Station.Notification;
using HD.Workflow.Core;
using HD.Workflow.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Workflow.Extensions.Notification
{
    public class WorkflowNotificationHandler : NotificationHandler<WorkflowNotification, WorkflowActivityInstance>
    {
        INoticeManager _noticeManager;
        INoticeEventManager _eventManager;
        INotificationQueue<Notice> _queue;
        ILogger _logger;

        public WorkflowNotificationHandler(INoticeManager noticeManager,
            INoticeEventManager eventManager,
            INotificationQueue<Notice> queue,
            ILogger<WorkflowNotificationHandler> logger
            ) : base(logger)
        {
            _noticeManager = noticeManager;
            _eventManager = eventManager;
            _queue = queue;
            _logger = logger;
        }
        protected override async Task<OperationResult> HandleNoticeAsync(NotificationContext context, WorkflowNotification notificationEvent, WorkflowActivityInstance resource)
        {
            var configName = GetConfigName(resource.State);
            _logger.LogDebug($"[WorkflowNotificationHandler][HandleNoticeAsync] {resource.ActivityName ?? ""} {resource.State.DisplayValue()}, event name: {configName}");

            if (configName != null)
            {
                var workflowEvent = resource.Parameters.GetValueOrDefault<WorkflowEvent>(configName);
                _logger.LogDebug($"[WorkflowNotificationHandler][HandleNoticeAsync] {resource.ActivityName ?? ""} {resource.State.DisplayValue()}, event data: {workflowEvent != null}");
                //if (workflowEvent != null)
                //{
                var activityKey = resource.Parameters.GetValueOrDefault<string>("_ActivityKey");
                _logger.LogDebug($"[WorkflowNotificationHandler][HandleNoticeAsync] {resource.ActivityName ?? ""} {resource.State.DisplayValue()}, key: {activityKey}");
                if (activityKey != null)
                {
                    var eventName = (activityKey + "_" + resource.State.StringValue()).ToLower();
                    var noticeEvent = await _eventManager.FindOrCreateByTypeAsync(nameof(WorkflowNotification), eventName);
                    _logger.LogDebug($"[WorkflowNotificationHandler][HandleNoticeAsync] {resource.ActivityName ?? ""} {resource.State.DisplayValue()}, notice event: {noticeEvent?.EventName ?? ""} {noticeEvent?.Disabled ?? false}");
                    if (noticeEvent != null && !noticeEvent.Disabled)
                    {
                        var options = resource.Parameters;
                        var parameters = new OptionCollection
                            {
                                { "WorkflowEvent", options.GetValueOrDefault<WorkflowEvent>(configName)},
                                { "WorkItemTypes", options.GetOption<IEnumerable<string>>("WorkItemTypes")},
                                { "WorkItemAssignment", options.GetValueOrDefault<bool>("WorkItemAssignment")},
                                { "TemplateId", options.GetValueOrDefault<Guid>("TemplateId")},
                                { "StoryId", options.GetValueOrDefault<Guid>("StoryId")},
                                { "Note", options.GetValueOrDefault<string>("Note")},
                                { "RemoteIpAddress", notificationEvent.RemoteIpAddress},
                                { "BasePath", options.GetOptionAsString("$BasePath")},
                                { "Provider", resource.ProviderName},
                                { "ProviderDescription", resource.ProviderDescription},
                                { "Options", resource.Parameters.GetOption<Dictionary<string, object>>("Options")}
                            };

                        OutputMapping(parameters, options);

                        var data = new WorkflowNoticeData
                        {
                            ActivityId = resource.ActivityId,
                            State = resource.State,
                            ExternalId = notificationEvent.ExternalId,
                            ExternalType = notificationEvent.ExternalType,
                            WorkflowId = notificationEvent.WorkflowId,
                            InvokeState = notificationEvent.InvokeState,
                            ActivityKey = activityKey,
                            Note = parameters.GetValueOrDefault<string>("Note"),
                            Parameters = parameters,
                            ActivityName = resource.ActivityName,
                            ActivityDescription = resource.ActivityDescription
                        };

                        var noticeModel = new Notice
                        {
                            EventId = noticeEvent.Id,
                            Data = JsonConvert.SerializeObject(data)
                        };
                        var user = options.GetOptionAsString("User");
                        if (!string.IsNullOrEmpty(user))
                        {
                            noticeModel.Sender = user;
                        }

                        var (state, notice) = await _noticeManager.AddAsync(noticeModel);
                        if (state.Succeeded)
                        {
                            _queue.Queue(notice);
                            _logger.LogInformation("[WorkflowNotificationHandler] enqueued notice {0} {1} {2}", notice.Id, notice.Event?.EventName ?? "", notice.Sender);
                        }
                        else
                        {
                            _logger.LogInformation("[WorkflowNotificationHandler] add notice failed {0}", state.ToString());
                            return state;
                        }
                    }
                }
                //}
            }
            return OperationResult.Success;
        }
        protected string GetConfigName(TaskState state)
        {
            return state == TaskState.Pending ? "OnActive"
                : state == TaskState.Processing ? "OnProcessing"
                : state == TaskState.Failed ? "OnFailure"
                : state == TaskState.Succeeded ? "OnSuccess"
                : null;
        }

        protected void OutputMapping(OptionCollection parameters, IDictionary<string, object> source)
        {

            var mapPattern = @"^\[(?<param>[\S]+)\]$";

            foreach (var map in source)
            {
                var match = Regex.Match(map.Key, mapPattern);
                if (match.Success)
                {
                    var paramName = match.Groups["param"].ToString();

                    if (map.Value != null && map.Value.ToString().StartsWith("$") && source.ContainsKey(map.Value.ToString()))
                    {
                        parameters[paramName] = source.GetValueOrDefault(map.Value.ToString());
                    }
                    else
                    {
                        parameters[paramName] = map.Value;
                    }
                }
            }
        }

    }

}
