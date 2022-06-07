using System;
using System.Threading.Tasks;
using HD.Station.Contents.Models;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Station.Notification.Extensions.Audit
{
    public class AssetMaterialStatusNoticeHandler : NotificationHandler<AssetMaterialNoticeEvent, Asset>
    {
        private INoticeManager _noticeManager;
        private INoticeEventManager _eventManager;
        private INotificationQueue<Notice> _queue;
        private ILogger _logger;
        private IContentStore _contentStore;


        public AssetMaterialStatusNoticeHandler(
            INoticeManager noticeManager,
            INoticeEventManager eventManager,
            INotificationQueue<Notice> queue,
            IContentStore contentStore,
            ILogger<AssetMaterialStatusNoticeHandler> logger
            )
        {
            _noticeManager = noticeManager;
            _eventManager = eventManager;
            _queue = queue;
            _logger = logger;
            _contentStore = contentStore;
        }
        protected override async Task<OperationResult> HandleNoticeAsync(NotificationContext context, AssetMaterialNoticeEvent notificationEvent, Asset resource)
        {
            if (resource != null)
            {
                var eventName = notificationEvent.Name;

                var noticeEvent = await _eventManager.FindOrCreateByTypeAsync(nameof(AssetMaterialNoticeEvent), eventName);

                if (noticeEvent != null && !noticeEvent.Disabled && resource.ContentId.HasValue)
                {

                    var content = await _contentStore.GetByIdAsync(resource.ContentId.Value);
                    if (content != null)
                    {
                        var contentMaterialModel = new ContentMaterialModel(content);
                        if (!string.Equals(contentMaterialModel.MaterialStatus, noticeEvent.Name, StringComparison.OrdinalIgnoreCase))
                        {
                            // content material status already same as request status
                            var updateContent = await _contentStore.UpdateMaterialStatusAsync(content, eventName);
                            if (!updateContent.Succeeded)
                            {
                                _logger.LogInformation("[AssetMaterialStatusNoticeHandler] Update content material status failed {0}", resource.ContentId);
                                context.Done(notificationEvent);
                                return OperationResult.Failed(null, updateContent.Message);
                            }
                        }
                        var data = new AssetMaterialNoticeData
                        {
                            AssetId = resource.Id,
                            ContentId = resource.ContentId.Value,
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
                        _logger.LogInformation("[AssetMaterialStatusNoticeHandler] enqueued notice {0}", notice.Id);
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
