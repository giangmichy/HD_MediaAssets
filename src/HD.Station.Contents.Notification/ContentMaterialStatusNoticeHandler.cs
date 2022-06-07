using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents;
using HD.Station.Contents.Data;
using HD.Station.Contents.Models;
using HD.Station.Contents.Stores;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Station.Notification.Extensions.Audit
{
    public class ContentMaterialStatusNoticeHandler : NotificationHandler<ContentMaterialNoticeEvent, Content>
    {
        private INoticeManager _noticeManager;
        private INoticeEventManager _eventManager;
        private INotificationQueue<Notice> _queue;
        private ILogger _logger;
        private IContentStore _contentStore;


        public ContentMaterialStatusNoticeHandler(
            INoticeManager noticeManager,
            INoticeEventManager eventManager,
            INotificationQueue<Notice> queue,
            IContentStore contentStore,
            ILogger<ContentMaterialStatusNoticeHandler> logger
            )
        {
            _noticeManager = noticeManager;
            _eventManager = eventManager;
            _queue = queue;
            _logger = logger;
            _contentStore = contentStore;
        }
        protected override async Task<OperationResult> HandleNoticeAsync(NotificationContext context, ContentMaterialNoticeEvent notificationEvent, Content resource)
        {
            if (resource != null)
            {
                var eventName = notificationEvent.Name;

                var noticeEvent = await _eventManager.FindOrCreateByTypeAsync(nameof(ContentMaterialNoticeEvent), eventName);

                if (noticeEvent != null && !noticeEvent.Disabled && resource.Id != null)
                {

                    var content = await _contentStore.GetByIdAsync(resource.Id);
                    if (content != null)
                    {
                        var data = new ContentMaterialNoticeData
                        {
                            ContentId = resource.Id,
                            MaterialStatus = eventName
                        };
                        var (state, notice) = await _noticeManager.AddAsync(new Notice
                        {
                            EventId = noticeEvent.Id,
                            Data = JsonConvert.SerializeObject(data)
                        });

                        if (!state.Succeeded)
                        {
                            return state;
                        }

                        _queue.Queue(notice);
                        _logger.LogInformation("[ContentMaterialStatusNoticeHandler] enqueued notice {0}", notice.Id);
                    }
                }
            }
            else
            {
                context.Done(notificationEvent);
            }
            return OperationResult.Success;
        }
    }
}
