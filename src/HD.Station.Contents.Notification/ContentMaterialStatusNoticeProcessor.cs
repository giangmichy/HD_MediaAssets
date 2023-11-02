using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets.Data;
using HD.Station.Security;
using HD.Station.Security.Services;
using HD.Workflow;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Station.Notification.Extensions.Audit
{
    public class ContentMaterialStatusNoticeProcessor : NotificationProcessor<ContentMaterialNoticeEvent, NotificationProcessingContext>
    {
        private ILogger _logger;
        private IContentsManager _contentManager;
        private IServiceProvider _serviceProvider;
        IResourceAuthorizationService _resourceAuthorizationService;
        private readonly IStringLocalizer _localizer;

        public ContentMaterialStatusNoticeProcessor(
            IContentsManager contentsManager,
            IServiceProvider serviceProvider,
            ILogger<ContentMaterialStatusNoticeProcessor> logger
            , IResourceAuthorizationService resourceAuthorizationService
                , IStringLocalizer<ContentMaterialStatusNoticeProcessor> localizer
            )
        {
            _contentManager = contentsManager;
            _serviceProvider = serviceProvider;
            _logger = logger;
            _resourceAuthorizationService = resourceAuthorizationService;
            _localizer = localizer;
        }
        protected override async Task ProcessNoticeAsync(NotificationProcessingContext context)
        {
            try
            {
                var notice = context.Notice;
                var noticeEvent = notice.Event;
                _logger.LogDebug($"[ContentMaterialStatusNoticeProcessor][{noticeEvent.Name}] Begin proceesing");

                var data = JsonConvert.DeserializeObject<ContentMaterialNoticeData>(notice.Data);
                if (data.ContentId == Guid.Empty)
                {
                    context.Done();
                    return;
                }
                var (contentState, content) = await _contentManager.GetByIdAsync(data.ContentId);
                if (content != null)
                {
                    if (!string.IsNullOrEmpty(data.MaterialStatus))
                    {
                        var _userManager = _serviceProvider.GetRequiredService<UserManager>();
                        var _messageManager = _serviceProvider.GetRequiredService<IUserMessageManager>();

                        var sender = notice.Sender ?? content.CreatedUser;
                        var senderUser = (await _userManager.QueryAsync()).Where(u => u.UserName == sender).FirstOrDefault();
                        if (!string.IsNullOrEmpty(senderUser?.Culture))
                        {
                            CultureInfo.CurrentCulture = new CultureInfo(senderUser?.Culture);
                        }
                        var routes = new Dictionary<string, object>
                                {
                                    { "area", "MediaAssets"},
                                    { "controller", "Assets" },
                                    { "action", "Index"},
                                    { "contentId", data.ContentId}
                                };
                        var url = JsonConvert.SerializeObject(routes);
                        var noticeTitle = string.IsNullOrEmpty(senderUser?.UserName)
                            ? _localizer["{1} \"{0}\"", content.Name, noticeEvent.Name]
                            : _localizer["{1} \"{0}\" by {2}", content.Name, noticeEvent.Name, sender ?? ""];
                        var notices = new List<Message>();
                        // Notice to assgined user when assignment created/updated/changedUser
                        var users = await _resourceAuthorizationService.GetUsersAsync(new WorkflowAuthorizationRequirement() { Name = "Material" }, content);
                        if (users.Any())
                        {
                            foreach (var item in users.Where(a => !a.UserName.Equals(sender ?? "")))
                            {
                                notices.Add(new Message
                                {
                                    //NoticeId = notice.Id,
                                    //ToUser = item.UserName,
                                    //Title = _localizer["Update Content material status: {0} ==> {1}", content.Name, noticeTitle],
                                    ////Content = $"đề tài: \"{content.Name}\"",
                                    //Url = url

                                    NoticeId = notice.Id,
                                    ToUser = item.UserName,
                                    Title = noticeTitle,
                                    Content = _localizer["Update Content material status & {0} by {1} for Content : {2}", noticeTitle, sender ?? "", content.Name],
                                    Url = url
                                });
                            }
                        }
                        if (notices.Count > 0)
                        {
                            await _messageManager.AddMessagesAndSubscriptionAsync(notices, noticeEvent);
                        }
                    }
                    context.Done();
                }
                else
                {
                    _logger.LogDebug("[ContentMaterialStatusNoticeProcessor][{0}] Content not found when processing notice", data.ContentId);
                    context.Fail();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[ContentMaterialStatusNoticeProcessor][{0}] Exception when processing notice", ex.Message);
                context.Fail();
            }
        }
    }
}
