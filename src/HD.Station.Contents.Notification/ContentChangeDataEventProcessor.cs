using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents;
using HD.Station.Contents.Data;
using HD.Station.Notification.Assets;
using HD.Station.Security.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Station.Notification.Extensions.Audit
{
    public class ContentChangeDataEventProcessor : NotificationProcessor<Content, DataEventProcessingContext>
    {
        INotificationQueue<Notice> _queue;
        ILogger _logger;
        INoticeManager _noticeManager;
        INoticeEventManager _eventManager;
        IUserMessageManager _messageManager;
        IUserStore _userStore;
        IContentsManager _contentManager;
        IStringLocalizer _localizer;

        public ContentChangeDataEventProcessor(INoticeManager noticeManager,
            INotificationQueue<Notice> queue,
            INoticeEventManager eventManager,
            IUserMessageManager messageManager,
            IUserStore userStore,
            IContentsManager contentsManager,
            ILogger<ContentChangeDataEventProcessor> logger,
            IStringLocalizer<ContentChangeDataEventProcessor> localizer
            )
        {
            _queue = queue;
            _logger = logger;
            _noticeManager = noticeManager;
            _eventManager = eventManager;
            _userStore = userStore;
            _contentManager = contentsManager;
            _messageManager = messageManager;
            _localizer = localizer;
        }
        protected override async Task ProcessNoticeAsync(DataEventProcessingContext context)
        {
            var audit = context.DataEvent?.AuditInfo;
            var content = audit?.Entity as Content;
            try
            {
                _logger.LogDebug($"[ContentChangeDataEventProcessor][{0}] Start processing {content?.Code ?? "null"}");
                if (content != null)
                {
                    if (context.DataEvent.Equals(DataEvents.Modified))
                    {
                        var titleChanged = audit.CurrentValues.ContainsKey(nameof(Content.Name));
                        if (titleChanged)
                        {
                            var eventName = "TitleModified";
                            var noticeEvent = await _eventManager.FindOrCreateByTypeAsync(nameof(ContentChangeEvent), eventName);

                            if (noticeEvent != null && !noticeEvent.Disabled)
                            {
                                var (state, notice) = await _noticeManager.AddAsync(new Notice
                                {
                                    EventId = noticeEvent.Id,
                                    Data = JsonConvert.SerializeObject(new { content.Id })
                                });
                                var sender = audit.User;
                                var senderUser = await _userStore.Query().Where(u => u.UserName == sender).FirstOrDefaultAsync();
                                if (!string.IsNullOrEmpty(senderUser?.Culture))
                                {
                                    CultureInfo.CurrentCulture = new CultureInfo(senderUser?.Culture);
                                }
                                var originTitle = audit.OriginalValues.ContainsKey(nameof(Content.Name)) ? audit.OriginalValues[nameof(Content.Name)] : null;
                                var noticeTitle = _localizer["{2} {1} \"{0}\"", originTitle ?? content.Name, noticeEvent.Name, sender];
                                var routes = new Dictionary<string, object>
                                        {
                                            { "area", "PreProduction"},
                                            { "controller", "Story" },
                                            { "action", "Detail"},
                                            { "id", content.Id}
                                        };
                                var url = JsonConvert.SerializeObject(routes);
                                IEnumerable<Message> notices = new List<Message>
                                {
                                    new Message
                                    {
                                        NoticeId = notice.Id,
                                        ToUser = content.CreatedUser,
                                        Title = noticeTitle,
                                        Content = $"\"{content.Name}\"",
                                        Url = url
                                    }
                                };
                                notices = notices.DistinctByUser(sender);
                                if (notices.Count() > 0)
                                {
                                    await _messageManager.AddMessagesAndSubscriptionAsync(notices, noticeEvent);
                                }
                            }
                        }
                        else
                        {
                            _logger.LogDebug("[ContentChangeDataEventProcessor][{0}] Content title not change. {1}", content.Code, JsonConvert.SerializeObject(audit.CurrentValues));
                        }
                    }
                }
                else
                {
                    _logger.LogDebug("[ContentChangeDataEventProcessor][{0}] Content not found when processing notice");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[ContentChangeDataEventProcessor][{0}] Exception when processing notice", ex.Message);
            }
        }
    }
}
