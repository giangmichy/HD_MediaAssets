using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents;
using HD.Station.MediaAssets;
using HD.Station.Security;
using HD.Station.Security.Services;
using HD.Workflow;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Station.Notification.Extensions.Audit
{
    public class AssetMaterialStatusNoticeProcessor : NotificationProcessor<AssetMaterialNoticeEvent, NotificationProcessingContext>
    {
        private ILogger _logger;
        private IContentsManager _contentManager;
        private AssetManager AssetManager;
        private IServiceProvider _serviceProvider;
        IResourceAuthorizationService _resourceAuthorizationService;
        private readonly IStringLocalizer _localizer;

        public AssetMaterialStatusNoticeProcessor(
            IContentsManager contentsManager,
            IServiceProvider serviceProvider,
            ILogger<AssetMaterialStatusNoticeProcessor> logger
            , IResourceAuthorizationService resourceAuthorizationService
                , IStringLocalizer<AssetMaterialStatusNoticeProcessor> localizer
            , AssetManager assetManager
            )
        {
            _contentManager = contentsManager;
            _serviceProvider = serviceProvider;
            _logger = logger;
            _resourceAuthorizationService = resourceAuthorizationService;
            _localizer = localizer;
            AssetManager = assetManager;
        }
        protected override async Task ProcessNoticeAsync(NotificationProcessingContext context)
        {
            try
            {
                var notice = context.Notice;
                var noticeEvent = notice.Event;
                _logger.LogDebug($"[AssetMaterialStatusNoticeProcessor][{noticeEvent.Name}] Begin proceesing");

                var data = JsonConvert.DeserializeObject<AssetMaterialNoticeData>(notice.Data);
                if (data.ContentId == Guid.Empty)
                {
                    context.Done();
                    return;
                }
                var (assetState, asset) = await AssetManager.GetByIdAsync(data.AssetId);
                if (!(assetState.Succeeded && asset != null))
                {
                    _logger.LogDebug("[AssetMaterialStatusNoticeProcessor][{0}] Asset not found when processing notice", data.AssetId);
                    context.Fail();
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
                                    { "assetId", data.AssetId}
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
                                    //Title = _localizer["Update Asset material status: in {0} & {1} ==> {2}", content.Name,asset.Name, noticeTitle],
                                    ////Content = $"đề tài: \"{content.Name}\"",
                                    //Url = url

                                    NoticeId = notice.Id,
                                    ToUser = item.UserName,
                                    Title = noticeTitle,
                                    Content = _localizer["Update Asset material status & {0} by {1} for Asset : {2} & Content : {3}", noticeTitle, sender ?? "", asset.Name, content.Name],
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
                    _logger.LogDebug("[AssetMaterialStatusNoticeProcessor][{0}] Content not found when processing notice", data.ContentId);
                    context.Fail();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("[AssetMaterialStatusNoticeProcessor][{0}] Exception when processing notice", ex.Message);
                context.Fail();
            }
        }
    }
}
