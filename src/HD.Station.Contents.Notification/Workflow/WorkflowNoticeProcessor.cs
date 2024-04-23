using HD.Station.Contents;
using HD.Station.Contents.Data;
using HD.Station.Notification;
using HD.Station.Notification.Data;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Workflow.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Stores;
using System.Globalization;

namespace HD.Workflow.Extensions.Notification
{
    public class WorkflowNotificationProcessor : NotificationProcessor<WorkflowNotification, NotificationProcessingContext>
    {
        IUserStore _userStore;
        IContentStore _contentStore;
        IStringLocalizer _localizer;
        IUserMessageManager _messageManager;
        IMailManager _mailManager;
        ISmsStore _smsStore;
        IResourceAuthorizationService _authorizationService;
        IUrlHelper _urlHelper;
        INoticeSubcriptionsService _subscriptionService;
        IRazorViewToStringRenderer _renderer;

        public WorkflowNotificationProcessor(IServiceProvider serviceProvider
            , IContentStore contentStore
            , IStringLocalizer<WorkflowNotificationProcessor> localizer
            , IUserStore userStore
            , IUserMessageManager messageManager
            , IMailManager mailManager
            , IResourceAuthorizationService authorizationService
            , ISmsStore smsStore
            , ILogger<WorkflowNotificationProcessor> logger)
        {
            _contentStore = contentStore;
            _logger = logger;
            _userStore = userStore;
            _localizer = localizer;
            _messageManager = messageManager;
            _mailManager = mailManager;
            _authorizationService = authorizationService;
            _urlHelper = serviceProvider.GetService<IUrlHelper>();
            _subscriptionService = serviceProvider.GetService<INoticeSubcriptionsService>();
            _renderer = serviceProvider.GetService<IRazorViewToStringRenderer>();
            _smsStore = smsStore;

        }

        protected override async Task ProcessNoticeAsync(NotificationProcessingContext context)
        {
            try
            {
                var notice = context.Notice;
                var noticeEvent = notice.Event;
                var data = JsonConvert.DeserializeObject<WorkflowNoticeData>(notice.Data);
                var options = data.Parameters;
                if (data.ExternalType == ExternalType.Content)
                {
                    var workflowEvent = options.GetOption<WorkflowEvent>("WorkflowEvent");
                    var content = await _contentStore.GetByIdAsync(data.ExternalId);
                    if (content != null)
                    {
                        var needAuthorizedUsers =
                             (workflowEvent?.NoticeTo?.ToApprove ?? false)
                            || (workflowEvent?.MailTo?.ToApprove ?? false)
                            || (workflowEvent?.SmsTo?.ToApprove ?? false)
                            ;
                        var authorizedUsers = needAuthorizedUsers ? await GetUsersByPermissionAsync(data, content) : null;
                        var author = content.CreatedUser;
                        var query = _userStore.Query();
                        var authorUser = query.Where(u => u.UserName == author).FirstOrDefault();

                        var sender = notice.Sender;
                        var senderUser = query.Where(u => u.UserName == sender).FirstOrDefault();
                        if (!string.IsNullOrEmpty(senderUser?.Culture))
                        {
                            CultureInfo.CurrentCulture = new CultureInfo(senderUser.Culture);
                        }
                        var key = data.ActivityKey.ToLower();
                        if (workflowEvent != null)
                        {
                            var routes = new Dictionary<string, object>();

                            if (key.Contains("media"))
                            {
                                if (key.Contains("approve"))
                                {
                                    routes["action"] = "Files";
                                    routes["controller"] = "Story";
                                    routes["area"] = "PreProduction";
                                    routes["id"] = content.Id;
                                }
                                else
                                {
                                    routes["action"] = "Index";
                                    routes["controller"] = "Content";
                                    routes["area"] = "MAM";
                                    routes["id"] = content.Id;
                                }
                            }
                            else
                            {
                                var templateId = options.GetValueOrDefault<Guid>("TemplateId");
                                if (key.Contains("booking_approve") || templateId != Guid.Empty)
                                {
                                    routes["action"] = "Booking";
                                    routes["controller"] = "Story";
                                    routes["area"] = "PreProduction";
                                    routes["id"] = content.Id;
                                    var storyId = options.GetValueOrDefault<Guid>("StoryId");
                                    if (storyId != Guid.Empty)
                                    {
                                        routes["storyId"] = storyId;
                                    }
                                }
                                else
                                {
                                    routes["action"] = "Detail";
                                    routes["controller"] = "Story";
                                    routes["area"] = "PreProduction";
                                    routes["id"] = content.Id;
                                    var storyId = options.GetValueOrDefault<Guid>("StoryId");
                                    if (storyId != Guid.Empty)
                                    {
                                        routes["storyId"] = storyId;
                                    }
                                }
                            }
                            var approveRoutes = routes.ToDictionary(kv => kv.Key, kv => kv.Value);


                            sender = data.State == TaskState.Pending || data.State == TaskState.Processing ? authorUser?.UserName : senderUser?.UserName;
                            sender = sender ?? notice.Sender;
                            var senderName = data.State == TaskState.Pending || data.State == TaskState.Processing ? authorUser?.FullName ?? authorUser?.UserName : senderUser?.FullName ?? senderUser?.UserName;
                            senderName = senderName ?? sender;
                            var noticeTarget = workflowEvent?.NoticeTo;
                            if (noticeTarget != null)
                            {
                                var noticeTitle = string.IsNullOrEmpty(senderName)
                                    ? _localizer["{1} \"{0}\"", content.Name, noticeEvent.Name]
                                    : _localizer["{1} \"{0}\" by {2}", content.Name, noticeEvent.Name, senderName];
                                var notices = new List<Message>();
                                if (noticeTarget.ToAuthor && !string.IsNullOrWhiteSpace(author))
                                {
                                    _logger.LogDebug($"[WorkflowNoticeProcessor][{noticeEvent.Name}] Add notice to Author {author}");
                                    notices.Add(new Message
                                    {
                                        ToUser = author,
                                        NoticeId = notice.Id,
                                        Title = noticeTitle,
                                        Content = data.Note,
                                        Url = JsonConvert.SerializeObject(routes)
                                    });
                                }
                                _logger.LogDebug($"[WorkflowNoticeProcessor][{noticeEvent.Name}] ToApprove: {noticeTarget.ToApprove} Approvers: {string.Join(",", authorizedUsers?.Select(u => u.UserName) ?? new string[] { })}");
                                if (noticeTarget.ToApprove && authorizedUsers != null)
                                {
                                    var messages = new List<Message>();
                                    foreach (var u in authorizedUsers)
                                    {
                                        messages.Add(new Message
                                        {
                                            ToUser = u.UserName,
                                            NoticeId = notice.Id,
                                            Title = noticeTitle,
                                            Content = data.Note,
                                            Url = JsonConvert.SerializeObject(approveRoutes)
                                        });
                                    }

                                    _logger.LogDebug($"[WorkflowNoticeProcessor][{noticeEvent.Name}] Add {messages.Count()} notices to Approvers");
                                    notices.AddRange(messages);
                                }
                                if (noticeTarget.ToManager)
                                {

                                }
                                if (noticeTarget.ToUsers != null && noticeTarget.ToUsers.Length > 0)
                                {
                                    _logger.LogDebug($"[WorkflowNoticeProcessor][{noticeEvent.Name}] Add notice to Users: {string.Join(",", noticeTarget.ToUsers)}");
                                    foreach (var toUser in noticeTarget.ToUsers)
                                    {
                                        notices.Add(new Message
                                        {
                                            ToUser = toUser,
                                            NoticeId = notice.Id,
                                            Title = noticeTitle,
                                            Content = data.Note,
                                            Url = JsonConvert.SerializeObject(routes)
                                        });
                                    }
                                }
                                if (notices.Count > 0)
                                {
                                    var distinctedNotices = notices.DistinctByUser();
                                    var users = string.Join(",", distinctedNotices.Select(n => n.ToUser));
                                    _logger.LogDebug($"[WorkflowNoticeProcessor][{noticeEvent.EventName}] Notice to {users}");
                                    await _messageManager.AddMessagesAndSubscriptionAsync(distinctedNotices, noticeEvent);
                                }
                                else
                                {
                                    _logger.LogDebug($"[WorkflowNoticeProcessor][{noticeEvent.EventName}] Notices is empty");
                                }
                            }

                            var mailTarget = workflowEvent?.MailTo;
                            if (mailTarget != null)
                            {
                                var url = routes.Count == 4 ? _urlHelper?.Action(routes["action"].ToString(), routes["controller"].ToString(), new { area = routes["area"], id = routes["id"] }) : null;
                                var desc = !string.IsNullOrEmpty(noticeEvent.Description) ? noticeEvent.Description : noticeEvent.Name;
                                var mailSubject = _localizer["{0} - \"{1}\" by {2}", desc, content.Name, senderName];
                                var mailContent = url != null ? _localizer["{1} <a href='{4}'>\"{0}\"</a> by {2} with comment \"{3}\", at {4}",
                                    content.Name, noticeEvent.Name, sender, data.Note, DateTimeOffset.Now, url] :
                                    _localizer["{1} \"{0}\" by {2} with comment \"{3}\", at {4}", content.Name, noticeEvent.Name, sender, data.Note, DateTimeOffset.Now]
                                    ;
                                var mail = new Mail
                                {
                                    Subject = mailSubject,
                                    Content = mailContent,
                                    NoticeId = notice.Id
                                };
                                var mailTos = new List<string>();
                                if (mailTarget.ToAuthor && !string.IsNullOrEmpty(authorUser?.Email) && authorUser.EmailConfirmed)
                                {
                                    mailTos.Add(authorUser.Email);
                                }
                                if (mailTarget.ToApprove && authorizedUsers != null)
                                {
                                    //TODO: send to confirmed email only
                                    mailTos.AddRange(authorizedUsers.Where(u => u.EmailConfirmed && !string.IsNullOrEmpty(u.Email)).Select(u => u.Email));
                                }
                                if (mailTarget.ToManager)
                                {

                                }
                                if (mailTarget.ToUsers != null && mailTarget.ToUsers.Length > 0)
                                {
                                    var users = query.Where(u => mailTarget.ToUsers.Contains(u.UserName) && u.EmailConfirmed && !string.IsNullOrEmpty(u.Email));
                                    foreach (var user in users)
                                    {
                                        mailTos.Add(user.Email);
                                    }
                                }
                                if (mailTarget.Tos != null && mailTarget.Tos.Length > 0)
                                {
                                    mailTos.AddRange(mailTarget.Tos);
                                }

                                var mailCcs = new List<string>();
                                if (mailTarget.Ccs != null && mailTarget.Ccs.Length > 0)
                                {
                                    mailCcs.AddRange(mailTarget.Ccs);
                                }
                                if (mailTarget.CCUsers != null && mailTarget.CCUsers.Length > 0)
                                {
                                    var users = query.Where(u => mailTarget.CCUsers.Contains(u.UserName) && u.EmailConfirmed && !string.IsNullOrEmpty(u.Email));
                                    foreach (var user in users)
                                    {
                                        mailCcs.Add(user.Email);
                                    }
                                }

                                // check subscriptions
                                var (mailSubState, mailToSubs) = await _subscriptionService.GetEmailSubscriptionsAsync(noticeEvent, mailTos.ToArray());
                                if (mailSubState.Succeeded)
                                {
                                    _logger.LogDebug("[WorkflowNoticeProcessor][{0}] Check email to subscriptions {1} on {2}", data.ExternalId, mailToSubs.Count(), mailTos.Count);
                                    mailTos = mailToSubs.ToList();
                                }
                                else
                                {
                                    _logger.LogWarning("[WorkflowNoticeProcessor][{0}] Check email to subscriptions failed {1}", data.ExternalId, mailSubState.ToString());
                                }
                                if (mailCcs.Any())
                                {
                                    var (mailSubState2, mailCcSubs) = await _subscriptionService.GetEmailSubscriptionsAsync(noticeEvent, mailCcs.ToArray());
                                    if (mailSubState2.Succeeded)
                                    {
                                        _logger.LogDebug("[WorkflowNoticeProcessor][{0}] Check email cc subscriptions {1} on {2}", data.ExternalId, mailCcSubs.Count(), mailCcs.Count);
                                        mailCcs = mailCcSubs.ToList();
                                    }
                                    else
                                    {
                                        _logger.LogWarning("[WorkflowNoticeProcessor][{0}] Check email cc subscriptions failed {1}", data.ExternalId, mailSubState2.ToString());
                                    }
                                }

                                if (mailTos.Any())
                                {
                                    mail.To = string.Join(",", mailTos.Distinct())?.Trim(',');
                                    mail.CC = mailCcs.Count > 0 ? string.Join(",", mailCcs.Distinct())?.Trim(',') : null;
                                    mail.State = NoticeState.Empty;
                                    if (mail.To != null)
                                    {
                                        if (_renderer != null)
                                        {
                                            try
                                            {
                                                mail.Content = await _renderer.RenderViewToStringAsync("/Features/Workflow/Shared/Templates/WorkflowEvent.cshtml", new EmailTemplateModel
                                                {
                                                    User = sender,
                                                    IPAddress = options.GetOptionAsString("RemoteIpAddress"),
                                                    Description = data.Note,
                                                    Event = notice.Event.Name,
                                                    ContentName = content.Code + " - " + content.Name,
                                                    Time = notice.CreatedDate,
                                                    Url = (options.GetOptionAsString("BasePath") ?? "") + url
                                                });
                                            }
                                            catch (Exception ex)
                                            {
                                                _logger.LogWarning("[WorkflowNoticeProcessor][{0}] Failed to render email content {1}", ex.Message);
                                            }
                                        }
                                        await _mailManager.AddAsync(mail);
                                    }
                                }

                            }

                            var smsTarget = workflowEvent?.SmsTo;
                            if (smsTarget != null)
                            {
                                var smsTos = new List<string>();
                                if (smsTarget.ToAuthor && !string.IsNullOrWhiteSpace(authorUser?.PhoneNumber) && authorUser.PhoneNumberConfirmed)
                                {
                                    smsTos.Add(authorUser.PhoneNumber);
                                }
                                if (smsTarget.ToApprove && authorizedUsers != null)
                                {
                                    //TODO: send to confirmed email only
                                    smsTos.AddRange(authorizedUsers.Where(u => !string.IsNullOrWhiteSpace(u.PhoneNumber) && u.PhoneNumberConfirmed)
                                        .Select(u => u.PhoneNumber));
                                }
                                if (smsTarget.ToManager)
                                {

                                }
                                if (smsTarget.ToUsers != null && smsTarget.ToUsers.Length > 0)
                                {
                                    var users = query.Where(u => smsTarget.ToUsers.Contains(u.UserName) && !string.IsNullOrWhiteSpace(u.PhoneNumber) && u.PhoneNumberConfirmed);
                                    foreach (var user in users)
                                    {
                                        smsTos.Add(user.PhoneNumber);
                                    }
                                }
                                if (smsTarget.ToNumber != null)
                                {
                                    smsTos.AddRange(smsTarget.ToNumber.Split(',', ';'));
                                }

                                if (smsTos.Count > 0)
                                {
                                    var message = _localizer["{1} \"{0}\"", content.Name, noticeEvent.Name]; ;
                                    await _smsStore.AddRangeAsync(smsTos.Select(number => new Sms
                                    {
                                        Message = message,
                                        NoticeId = notice.Id,
                                        PhoneNumber = number,
                                        State = NoticeState.Empty
                                    }));
                                }
                            }
                        }


                        context.Done();
                    }
                    else
                    {
                        _logger.LogDebug("[WorkflowNoticeProcessor][{0}] Content not found when processing notice", data.ExternalId);
                        context.Fail();
                    }
                }
                else
                {
                    _logger.LogDebug("[WorkflowNoticeProcessor][{0}] ExternalType {1} not supported", data.ExternalId, data.ExternalType.DisplayValue());
                }

            }
            catch (Exception ex)
            {
                _logger.LogError("[WorkflowNoticeProcessor][Exception] Exception when processing notice. {0}\n{1}", ex.Message, ex.StackTrace);
                context.Fail();
            }
        }

        async Task<IEnumerable<Users>> GetUsersByPermissionAsync(WorkflowNoticeData noticeData, Content content)
        {
            var operation = new WorkflowAuthorizationRequirement
            {
                Name = noticeData.ActivityKey
            };
            var users = await _authorizationService.GetUsersAsync(operation, content);
            _logger.LogDebug("[WorkflowNoticeProcessor][AuthorizedUsers] {0} {1}", operation.Name, JsonConvert.SerializeObject(users.ToDictionary(u => u.UserName, u => u.EmployeeId)));
            return users;
        }

        protected string GetConfigName(TaskState state)
        {
            return state == TaskState.Pending ? "OnActive"
                : state == TaskState.Processing ? "OnProcessing"
                : state == TaskState.Failed ? "OnFailure"
                : state == TaskState.Succeeded ? "OnSuccess"
                : null;
        }
    }

}
