using System.Globalization;
using HD.Station.App;
using HD.Station.Audit;
using HD.Station.Contents.Data;
using HD.Station.Contents.Features.MAM.History.Models;
using HD.Station.Contents.Manager;
using HD.Station.Contents.Models;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.Notification;
using HD.Station.Notification.Data;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Station.Security.Services;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.Infrastructure.Implementation;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace HD.Station.Contents.Features.MAM.History
{
    [Area("MAM")]
    public class HistoryController : MAMController
    {
        IOptionsSnapshot<StoreOptions> _mediaAssetOptions;
        public string AssetSchema => _mediaAssetOptions.Value?.Schema ?? "MediaAssets";
        //private HistoryManager HistoryManager { get; set; }
        private IContentsManager ContentManager { get; set; }
        private AssetManager AssetManager { get; set; }
        private IContentDeletedManager ContentDeletedManager { get; set; }
        private IContentLogManager ContentLogManager { get; set; }
        private IContentRunLogsManager ContentRunLogsManager { get; set; }
        private IAssetDeletedManager AssetDeletedManager { get; set; }
        private AssetDownloadManager AssetDownloadManager { get; set; }
        private IAuditManager AuditManager { get; set; }
        private IMailStore MailStore { get; set; }
        private INoticeStore NoticeStore { get; set; }
        private INoticeEventStore NoticeEventSt { get; set; }

        private IProgrammeManager _programmeManager;
        private IProgrammeGroupManager _programmeGroupManager;
        private IChannelManager _channelManager;
        private UserManager UserManager { get; set; }
        private IStringLocalizer<HistoryController> Localizer { get; set; }
        IOptionsSnapshot<AssetOptions> _assetOptions;
        IOptionsSnapshot<ContentOptions> _contentOptions;
        private ISecurityGroupStore<Groups, Users, Roles> _groupStore;

        public HistoryController(
            IOptionsSnapshot<StoreOptions> mediaAssetOptions
            , IContentsManager contentManager
            , AssetManager assetManager
            , IContentDeletedManager contentDeletedManager
            , IContentLogManager contentLogManager
            , IContentRunLogsManager contentRunLogsManager
            , IAssetDeletedManager assetDeletedManager
            , AssetDownloadManager assetDownloadManager
            , IAuditManager auditManager
            , IStringLocalizer<HistoryController> localizer
            , IProgrammeGroupManager programmeGroupManager
            , IProgrammeManager programmeManager
            , IChannelManager channelManager
            , UserManager userManager
            , IMailStore mailStore
            , INoticeStore noticeStore
            , INoticeEventStore noticeEventSt

            , IOptionsSnapshot<AssetOptions> assetOptions
            , IOptionsSnapshot<ContentOptions> contentOptions
            , ISecurityGroupStore<Groups, Users, Roles> groupStore

            )
        {
            _mediaAssetOptions = mediaAssetOptions;
            ContentManager = contentManager;
            AssetManager = assetManager;
            ContentDeletedManager = contentDeletedManager;
            ContentLogManager = contentLogManager;
            ContentRunLogsManager = contentRunLogsManager;
            AssetDeletedManager = assetDeletedManager;
            AssetDownloadManager = assetDownloadManager;
            AuditManager = auditManager;
            Localizer = localizer;
            MailStore = mailStore;
            NoticeStore = noticeStore;
            NoticeEventSt = noticeEventSt;
            _programmeManager = programmeManager;
            _programmeGroupManager = programmeGroupManager;
            _channelManager = channelManager;
            UserManager = userManager;
            _assetOptions = assetOptions;
            _contentOptions = contentOptions;
            _groupStore = groupStore;
        }

        [HttpGet]
        [Permission(nameof(Operations.Read))]
        public async Task<IActionResult> IndexAsync(Guid id)
        {
            try
            {
                var (st, content) = await ContentManager.ReadByIdAsync(id);
                if (st.Succeeded)
                {
                    if (content != null)
                    {
                        return View(content);
                    }
                    else
                    {
                        ViewBag.Notices.Add(AlertModel.Error("Content Not found"));
                    }
                }
                else
                {
                    ViewBag.Notices.Add(AlertModel.Error(st.Message));
                }
            }
            catch (Exception ex)
            {
                ViewBag.Notices.Add(AlertModel.Error(ex.Message));
            }
            return View();
        }

        //[HttpGet]
        //[Permission(nameof(Operations.Read))]
        //public async Task<IActionResult> TestAsync()
        //{
        //    return View(new ContentLogViewModel() { });
        //}

        [HttpPost]
        [Permission(nameof(Operations.Read))]
        public async Task<IActionResult> ReadAsync([DataSourceRequest] DataSourceRequest request, Guid id, [FromForm] string filterText, ContentHistoryType contentHistoryType)
        {
            var result = new List<HistoryContentModel>();
            var descriptor = request.Filters.SelectMemberDescriptors().Where(f => f.Member == "DateTime").FirstOrDefault();
            var zone = new TimeSpan();
            if (descriptor != null)
            {
                var dateStr = descriptor.Value.ToString();

                var datesStr = dateStr.Split(" (");
                try
                {
                    var dateOffset = DateTimeOffset.ParseExact(datesStr[0],
                        "ddd MMM dd yyyy HH:mm:ss 'GMT'K",
                        CultureInfo.InvariantCulture);
                    zone = dateOffset.Offset;
                    var date = dateOffset.DateTime;
                    descriptor.Member = "Date";
                    descriptor.Value = date;
                }
                catch (Exception ex)
                {
                    descriptor.Member = "Date";
                    descriptor.Value = DateTime.Now.Date;
                }

            }
            switch (contentHistoryType)
            {
                case ContentHistoryType.Audit:
                    {
                        var (oResult, contentAudit) = (await AuditManager.GetObjectHistoryAsync<Content>(new { id }, AssetSchema))
                                ;
                        if (oResult.Succeeded)
                        {
                            result.AddRange(contentAudit
                                .Where(a => (string.IsNullOrEmpty(filterText)
                                    || (!string.IsNullOrEmpty(a.User) && a.User.Contains(filterText))
                                    || (!string.IsNullOrEmpty(a.State) && a.State.Contains(filterText))
                                    || (a.OriginalValues.Any() && JsonConvert.SerializeObject(a.OriginalValues, Formatting.None).Contains(filterText))
                                    || (a.CurrentValues.Any() && JsonConvert.SerializeObject(a.CurrentValues, Formatting.None).Contains(filterText))
                                ))
                                .Select(a => new HistoryContentModel()
                                {
                                    Action = a.State,
                                    Description = string.Join(",", a.OriginalValues?.Select(k => k.Key)?.Distinct().Select(s => Localizer[s].Value).ToList() ?? new List<string>()), /*"Original Value =" + JsonConvert.SerializeObject(a.OriginalValues, Formatting.None) + " & Current = " +*/
                                    DateTime = a.DateTime,
                                    Date = a.DateTime.ToOffset(zone).Date,
                                    User = a.User,
                                    Audit = a,
                                    AuditProperties = a.CurrentValues?.Select(b => b.Key).ToArray()
                                })
                                )
                            ;
                        }
                        var (oResult1, episodeAudit) = (await AuditManager.GetObjectHistoryAsync<ContentEpisode>(new { id }, AssetSchema))
                                ;
                        if (oResult1.Succeeded)
                        {
                            result.AddRange(episodeAudit
                                .Where(a => (string.IsNullOrEmpty(filterText)
                                    || (!string.IsNullOrEmpty(a.User) && a.User.Contains(filterText))
                                    || (!string.IsNullOrEmpty(a.State) && a.State.Contains(filterText))
                                    || (a.OriginalValues.Any() && JsonConvert.SerializeObject(a.OriginalValues, Formatting.None).Contains(filterText))
                                    || (a.CurrentValues.Any() && JsonConvert.SerializeObject(a.CurrentValues, Formatting.None).Contains(filterText))
                                ))
                                .Select(a => new HistoryContentModel()
                                {
                                    Action = "Episode " + a.State,
                                    Description = string.Join(",", a.OriginalValues?.Select(k => k.Key)?.Distinct().Select(s => Localizer[s].Value).ToList() ?? new List<string>()), /*"Original Value =" + JsonConvert.SerializeObject(a.OriginalValues, Formatting.None) + " & Current = " +*/
                                    DateTime = a.DateTime,
                                    Date = a.DateTime.ToOffset(zone).Date,
                                    User = a.User,
                                    Audit = a,
                                    AuditProperties = a.CurrentValues?.Select(b => b.Key).ToArray()
                                })
                                )
                            ;
                        }
                        var (oResult2, ottAudit) = (await AuditManager.GetObjectHistoryAsync<OTT>(new { id }, AssetSchema))
                               ;
                        if (oResult2.Succeeded)
                        {
                            result.AddRange(ottAudit
                                .Where(a => (string.IsNullOrEmpty(filterText)
                                    || (!string.IsNullOrEmpty(a.User) && a.User.Contains(filterText))
                                    || (!string.IsNullOrEmpty(a.State) && a.State.Contains(filterText))
                                    || (a.OriginalValues.Any() && JsonConvert.SerializeObject(a.OriginalValues, Formatting.None).Contains(filterText))
                                    || (a.CurrentValues.Any() && JsonConvert.SerializeObject(a.CurrentValues, Formatting.None).Contains(filterText))
                                ))
                                .Select(a => new HistoryContentModel()
                                {
                                    Action = "OTT " + a.State,
                                    Description = string.Join(",", a.OriginalValues?.Select(k => k.Key)?.Distinct().Select(s => Localizer[s].Value).ToList() ?? new List<string>()), /*"Original Value =" + JsonConvert.SerializeObject(a.OriginalValues, Formatting.None) + " & Current = " +*/
                                    DateTime = a.DateTime,
                                    Date = a.DateTime.ToOffset(zone).Date,
                                    User = a.User,
                                    Audit = a,
                                    AuditProperties = a.CurrentValues?.Select(b => b.Key).ToArray()
                                })
                                )
                            ;
                        }
                        result.OrderByDescending(a => a.DateTime);
                    }
                    break;
                case ContentHistoryType.ContentLog:
                    {
                        result = (await ContentLogManager.QueryAsync(filterText))
                                .Where(a => a.ContentId.Equals(id))
                                .Select(a => new HistoryContentModel()
                                {
                                    Action = a.Name,
                                    Description = Localizer[a.Description ?? ""].Value,
                                    DateTime = a.CreatedDate,
                                    Date = a.CreatedDate.HasValue ? a.CreatedDate.Value.ToOffset(zone).Date : new DateTime(),
                                    User = a.User ?? "",
                                    ContentLog = a
                                }).OrderByDescending(a => a.DateTime)
                                .ToList();
                    }
                    break;
                case ContentHistoryType.AssetDownloaded:
                    {
                        var assets = (await AssetManager.QueryAsync(filterText))
                                .Where(a => a.ContentId.HasValue && a.ContentId.Equals(id))
                                .Select(a => a.Id)
                                ;
                        if (assets.Any())
                        {
                            result = (await AssetDownloadManager.QueryAsync(filterText))
                                    .Where(a => (string.IsNullOrEmpty(filterText) || a.FileName.Contains(filterText) || a.UserName.Contains(filterText)
                                        || a.Status.StringValue().Contains(filterText)
                                    ))
                                    .Where(a => a.AssetId.HasValue && assets.Contains(a.AssetId.Value))
                                    .Select(a => new HistoryContentModel()
                                    {
                                        Action = "Download",
                                        Description = Localizer[$"{a.FileName}[Id={a.AssetId}] & Status = {a.Status}"].Value,
                                        DateTime = a.CreatedDate,
                                        Date = a.CreatedDate.ToOffset(zone).Date,
                                        User = a.UserName,
                                        AssetDownload = a
                                    }).OrderByDescending(a => a.DateTime)
                                    .ToList();
                        }
                    }
                    break;
                case ContentHistoryType.MailSent:
                    {
                        try
                        {
                            var noticeEventIds = (await NoticeEventSt.FindAllAsync(m=>m.Email)).Select(m=>m.Id).ToList();
                            var noticeIds = (await NoticeStore.FindAllAsync(m =>noticeEventIds.Contains(m.EventId) && m.Data.Contains(id.ToString()))).Select(m => m.Id).ToList();

                            var mails = (await MailStore.FindAllAsync(m => noticeIds.Contains(m.NoticeId.Value)));
                            result = mails.Select(a => new HistoryContentModel()
                            {
                                Action = "Mail Sent",
                                Description = $"To: {a.To ?? "(none)"} | CC: {a.CC ?? "(none)"} | State: {a.State} | Sent: {a.SentDate?.ToString("yyyy-MM-dd HH:mm") ?? "(not sent)"}",
                                DateTime = a.CreatedDate,
                                Date = a.CreatedDate.Date,

                                //AssetDeleted = a
                            }).OrderByDescending(a => a.DateTime).ToList();


                        }
                        catch (Exception ex) {

                            throw new Exception(ex.Message);
                        }
                        

                    }
                    break;
                //case ContentHistoryType.ContentDelete:
                //{
                //    result = (await ContentDeletedManager.QueryAsync(filterText))
                //            .Where(a=>a.Id.Equals(id))
                //            .Select(a=>new HistoryContentModel()
                //            {
                //                Action = "Delete",
                //                Description = $"{a.Name}[Id = {a.Id}&Code = {a.Code}&Status = {a.Status}&Archived = {a.Archived}]",
                //                DateTime = a.RemovedDate,
                //                User = a.RemovedUser,
                //                ContentDeleted = a
                //            })
                //            .ToList();
                //}
                //break;
                case ContentHistoryType.AssetDeleted:
                    {
                        result = (await AssetDeletedManager.QueryAsync(filterText))
                            .Where(a => a.ContentId.HasValue && a.ContentId.Equals(id))
                            .Select(a => new HistoryContentModel()
                            {
                                Action = "Delete",
                                Description = $"{a.Name}[Id = {a.Id}&FileName = {a.FileName}&MimeType = {a.MimeType}&Size = {a.PackageSize}]",
                                DateTime = a.RemovedDate,
                                Date = a.RemovedDate.HasValue ? a.RemovedDate.Value.ToOffset(zone).Date : new DateTime(),
                                User = a.RemovedUser,
                                //AssetDeleted = a
                            }).OrderByDescending(a => a.DateTime)
                            .ToList();
                    }
                    break;
                case ContentHistoryType.ContentRunLogs:
                    {
                        result = (await ContentRunLogsManager.QueryAsync(filterText))
                               .Where(a => a.ContentId.Equals(id))
                               .Select(a => new HistoryContentModel()
                               {
                                   Action = a.Issuer ?? "",
                                   Description = a.Channel,
                                   DateTime = a.DateTime,
                                   Date = a.DateTime.ToOffset(zone).Date,
                                   User = a.Content.ModifiedUser ?? "",
                                   ContentRunLogs = a
                               }).OrderByDescending(a => a.DateTime)
                               .ToList();
                    }
                    break;
            }
            return Json(result.ToDataSourceResult(request));
        }

        [HttpGet]
        public async Task<IActionResult> GetAllContentAsync([DataSourceRequest] DataSourceRequest request)
        {
            var contents = await ContentManager.GetAllAsync();
            var vm = contents.Select(c => new HistoryContentViewModel()
            {
                Id = c.Id,
                Code = c.Code
            });
            return Json(vm.ToDataSourceResult(request));
        }
        [HttpGet]
        [Permission(nameof(Operations.Read))]
        public async Task<IActionResult> ContentAsync(Guid id, string filterText, ContentHistoryType historyType, string layout = "_Layout")
        {
            ViewBag.Layout = layout;
            ViewBag.SelectedHistoryType = historyType;
            ViewBag.DownloadStatusDic = new Dictionary<int, DownloadStatusContextual>
            {
                { DownloadStatus.New.IntValue(), new DownloadStatusContextual(){ Name = DownloadStatus.New.DisplayValue(), Contextual = "muted" }},
                { DownloadStatus.Started.IntValue(),new DownloadStatusContextual(){ Name = DownloadStatus.Started.DisplayValue(), Contextual = "info" }},
                { DownloadStatus.InProgress.IntValue(),new DownloadStatusContextual(){ Name = DownloadStatus.InProgress.DisplayValue(), Contextual = "primary" }},
                { DownloadStatus.Completed.IntValue(),new DownloadStatusContextual(){ Name = DownloadStatus.Completed.DisplayValue(), Contextual = "success" }},
                { DownloadStatus.Failed.IntValue(),new DownloadStatusContextual(){ Name = DownloadStatus.Failed.DisplayValue(), Contextual = "danger" }},
            };
            try
            {
                var (OResult, content) = await ContentManager.GetByIdAsync(id);
                if (OResult.Succeeded)
                {
                    if (content == null)
                    {
                        return NotFound();
                    }
                    return View(new HistoryContentViewModel(content) { FilterText = filterText });
                }
                else if (OResult.Exception != null && OResult.Exception is UnauthorizedAccessException)
                {
                    return Unauthorized();
                }
                else
                {
                    ViewBag.Notice = AlertModel.Error(OResult.ToString());
                }
            }
            catch (Exception ex)
            {
                return Json(ex.Message);
            }
            return View();
        }

        public async Task<IActionResult> ReportAsync()
        {
            var startDate = new DateTime(DateTimeOffset.Now.Year, DateTimeOffset.Now.Month, 1).AddMonths(-1);
           
            var model = new UserLogReportIndexViewModel
            {
                FromDate = startDate,
                ToDate = startDate.AddMonths(1).AddDays(-1),
                Action = HistoryAction.Download.IntValue(),
            };
            return View(model);
        }

        [Permission(nameof(IndexAsync))]
        public virtual async Task<IActionResult> ReadUserLogAsync([DataSourceRequest] DataSourceRequest request, UserLogFilter filter)
        {
            try
            {
                var result = new List<UserLogViewModel>();
                var startDate = new DateTime(DateTimeOffset.Now.Year, DateTimeOffset.Now.Month, 1).AddMonths(-1);


                if (!filter.FromDate.HasValue)
                {
                    filter.FromDate = startDate;

                }
                if (!filter.ToDate.HasValue)
                {
                    filter.ToDate = filter.FromDate.Value.AddMonths(1).AddDays(-1);

                }


                switch (filter.Action)
                {

                    case var action when action == HistoryAction.Download.IntValue():
                        {

                            result = (await ContentRunLogsManager.GetLogDownloadAsync(filter)).OrderByDescending(a => a.Date)
                                    .ToList();

                        }
                        break;

                    case var action when action == HistoryAction.Removed.IntValue():
                        {
                            result = (await ContentRunLogsManager.GetLogRemoveAsync(filter)).OrderByDescending(a => a.Date)
                                        .ToList();
                        }
                        break;
                    case var action when action == HistoryAction.Upload.IntValue():
                        {
                            var activityIds = _contentOptions.Value.UserLogOptions.UploadActivityIds?.ToList() ?? new List<Guid>();

                            result = (await ContentRunLogsManager.GetLogActivityRunningAsync(filter, activityIds)).OrderByDescending(a => a.Date)
                                        .ToList();
                        }
                        break;
                    case var action when action == HistoryAction.BroadCast.IntValue():
                        {
                            var activityId = _contentOptions.Value.UserLogOptions.BroadCastActivityId;
                            result = (await ContentRunLogsManager.GetLogBroadCastAsync(filter, activityId)).OrderByDescending(a => a.Date)
                                        .ToList();
                        }
                        break;
                    default:
                        {

                            var activityId = _contentOptions.Value.UserLogOptions.FilterCensors.FirstOrDefault(a => a.IntValue == filter.Action)?.ActivityId ?? Guid.Empty;
                            result = (await ContentRunLogsManager.GetLogCensorAsync(filter, activityId)).OrderByDescending(a => a.Date)
                                        .ToList();
                        }
                        break;

                }
                return Json(result.ToDataSourceResult(request));

            }
            catch (Exception ex)
            {
                return Json(new { ex.Message, ex.StackTrace });
            }
        }


        public async Task<IActionResult> ContentRunLogAsync()
        {
            var startDate = new DateTime(DateTimeOffset.Now.Year, DateTimeOffset.Now.Month, 1).AddMonths(-1);
            var model = new ContentRunLogIndexViewModel
            {
                FromDate = startDate,
                ToDate = startDate.AddMonths(1).AddDays(-1),
            };
            return View(model);
        }
        [Permission(nameof(IndexAsync))]
        public virtual async Task<IActionResult> ReadContentRunLogAsync([DataSourceRequest] DataSourceRequest request, ContentRunLogFilter filter,
            [FromServices] IContentRunLogsManager contentRunLogsManager
            )
        {
            try
            {
                var result = new List<UserLogViewModel>();
                var excludeProgrammmeIds = _contentOptions.Value.ReportRunLogExcludeProgrammeIds?.ToList() ?? new List<Guid>();

                if (!filter.FromDate.HasValue)
                {
                    filter.FromDate = new DateTime(DateTimeOffset.Now.Year, DateTimeOffset.Now.Month, 1).AddMonths(-1);

                }
                if (!filter.ToDate.HasValue)
                {
                    filter.ToDate = filter.FromDate.Value.AddMonths(1).AddDays(-1);

                }
                var query = (await contentRunLogsManager.QueryAsync())
    .Include(a => a.Content)
        .ThenInclude(a => a.Programme)
    .Include(a => a.Content)
        .ThenInclude(a => a.Group)
    .Where(a => a.DateTime < filter.ToDate.Value.AddDays(1))
     .Where(a => filter.DepartmentIds == null || filter.DepartmentIds.Count() == 0 || (a.Content.OUId.HasValue && filter.DepartmentIds.Contains(a.Content.OUId.Value)))
     .Where(a => excludeProgrammmeIds == null || excludeProgrammmeIds.Count() == 0
     || !a.Content.Programme.ProgrammeGroupId.HasValue || !excludeProgrammmeIds.Contains(a.Content.Programme.ProgrammeGroupId.Value))
    .Where(a => ((filter.ProgrammeGroupIds == null || filter.ProgrammeGroupIds.Count() == 0) && (filter.ProgrammeIds == null || filter.ProgrammeIds.Count() == 0)) ||
 ((filter.ProgrammeGroupIds != null && a.Content.Programme.ProgrammeGroupId.HasValue && filter.ProgrammeGroupIds.Contains(a.Content.Programme.ProgrammeGroupId.Value)))
 || (filter.ProgrammeIds != null && filter.ProgrammeIds.Contains(a.Content.ProgrammeId)))
    ;

              
                // Left join to identify ContentIds with DateTime < filter.FromDate
                var exclusionQuery = (await contentRunLogsManager.QueryAsync())
                    .Where(a => a.DateTime < filter.FromDate)
                    .Select(a => a.ContentId)
                    .Distinct();

                var finalQuery = (await query
                    .GroupJoin(exclusionQuery,
                        log => log.ContentId,
                        excl => excl,
                        (log, excl) => new { Log = log, Excl = excl })
                    .Where(x => !x.Excl.Any()) // Exclude ContentIds that have matches in exclusionQuery
                    .Select(x => x.Log)
                    .ToListAsync())
                    .GroupBy(a => a.ContentId)
                    .Select(g => g.OrderBy(a => a.DateTime).First())
                    .Select(a => new ContentRunLogViewModel
                    {
                        ContentName = a.Content.Name,
                        ProgrammeName = a.Content.Programme != null ? a.Content.Programme.Name : "",
                        BroadcastDate = a.DateTime,
                        Code = a.Code,
                        DepartmentName = a.Content.Group != null ? a.Content.Group.Name : ""
                    })
                    .OrderBy(a => a.BroadcastDate)
                    .ToList();

                return Json(finalQuery.ToDataSourceResult(request));

            }
            catch (Exception ex)
            {
                return Json(new { ex.Message, ex.StackTrace });
            }
        }
        [HttpGet]
        [Permission("ContentRunLog")]
        public async Task<IActionResult> ExportWordAsync([FromServices] IContentRunLogsManager contentRunLogsManager, ContentRunLogFilter filter)
        {
            var excludeProgrammmeIds = _contentOptions.Value.ReportRunLogExcludeProgrammeIds?.ToList() ?? new List<Guid>();

            if (!filter.FromDate.HasValue)
            {
                filter.FromDate = new DateTime(DateTimeOffset.Now.Year, DateTimeOffset.Now.Month - 1, 1);

            }
            if (!filter.ToDate.HasValue)
            {
                filter.ToDate = filter.FromDate.Value.AddMonths(1).AddDays(-1);

            }
            var query = (await contentRunLogsManager.QueryAsync())
   .Include(a => a.Content)
       .ThenInclude(a => a.Programme)
   .Include(a => a.Content)
       .ThenInclude(a => a.Group)
   .Where(a => a.DateTime < filter.ToDate.Value.AddDays(1))
    .Where(a => filter.DepartmentIds == null || filter.DepartmentIds.Count() == 0 || (a.Content.OUId.HasValue && filter.DepartmentIds.Contains(a.Content.OUId.Value)))
    .Where(a => excludeProgrammmeIds == null || excludeProgrammmeIds.Count() == 0
    || !a.Content.Programme.ProgrammeGroupId.HasValue || !excludeProgrammmeIds.Contains(a.Content.Programme.ProgrammeGroupId.Value))
   .Where(a => ((filter.ProgrammeGroupIds == null || filter.ProgrammeGroupIds.Count() == 0) && (filter.ProgrammeIds == null || filter.ProgrammeIds.Count() == 0)) ||
 ((filter.ProgrammeGroupIds != null && a.Content.Programme.ProgrammeGroupId.HasValue && filter.ProgrammeGroupIds.Contains(a.Content.Programme.ProgrammeGroupId.Value)))
 || (filter.ProgrammeIds != null && filter.ProgrammeIds.Contains(a.Content.ProgrammeId)))
   ;


            // Left join to identify ContentIds with DateTime < filter.FromDate
            var exclusionQuery = (await contentRunLogsManager.QueryAsync())
                .Where(a => a.DateTime < filter.FromDate)
                .Select(a => a.ContentId)
                .Distinct();

            var finalQuery = (await query
                .GroupJoin(exclusionQuery,
                    log => log.ContentId,
                    excl => excl,
                    (log, excl) => new { Log = log, Excl = excl })
                .Where(x => !x.Excl.Any()) // Exclude ContentIds that have matches in exclusionQuery
                .Select(x => x.Log)
                .ToListAsync())
                .GroupBy(a => a.ContentId)
                .Select(g => g.OrderBy(a => a.DateTime).First())
                .Select(a => new ContentRunLogViewModel
                {
                    ContentName = a.Content.Name,
                    ProgrammeName = a.Content.Programme != null ? a.Content.Programme.Name : "",
                    BroadcastDate = a.DateTime,
                    Code = a.Code,
                    DepartmentName = a.Content.Group != null ? a.Content.Group.Name : ""
                }).GroupBy(item => string.IsNullOrEmpty(item.DepartmentName) ? " " : item.DepartmentName)
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .GroupBy(item => item.ProgrammeName ?? " ")
                        .ToDictionary(
                            subGroup => subGroup.Key,
                            subGroup => subGroup.ToList()
                        )
                );

            var exportFileName = $"{Localizer["Report Content Run Log"].Value} {filter.FromDate.Value.ToString("dd-MM-yyyy")}_{filter.ToDate.Value.ToString("dd-MM-yyyy")}.docx";
            ViewBag.FileName = exportFileName;



            var model = new ContentRunLogExportViewModel()
            {
                GroupedContent = finalQuery,
                Filter = filter,
            };

            return View(model);

        }


        [HttpPost]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetProgrammesDropdownAsync(List<Guid>? channelIds)
        {

            var data = (await _programmeManager.QueryAsync()).Include(a => a.ProgrammeChannels)
                .Where(a => !a.Disabled)
                .Where(a => channelIds == null || channelIds.Count == 0 || a.ProgrammeChannels.Any(b => channelIds.Contains(b.ChannelId)))
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.Name }).OrderBy(item => item.Name)
            .ToList();
            return data;

        }

        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetProgrammeGroupsDropdownAsync()
        {
            var data = (await _programmeGroupManager.QueryAsync())
                .Where(a => !a.Disabled)
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.Name }).OrderBy(item => item.Name)
            .ToList();
            return data;

        }

        //get channels drop down list
        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetChannelsDropdownAsync()
        {
            var data = (await _channelManager.GetAllAsync())
                .Where(a => !a.Disabled)
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.Name }).OrderBy(item => item.Name)
            .ToList();
            return data;

        }
        //get users dropdown list
        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetUsersDropdownAsync()
        {
            var data = (await UserManager.QueryAsync())
                .Where(a => !a.Disabled)
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.UserName }).OrderBy(item => item.Name)
            .ToList();
            return data;
        }

        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetDepartmentsDropdownAsync()
        {
            var departmentLevel = OULevel.Department.IntValue();
            var departments = await _groupStore.Query()
                .Where(g => !g.Disabled && g.OULevel == departmentLevel)
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.Name }).OrderBy(item => item.Name)
            .ToListAsync();
            return departments;

        }

        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetProgrammesRunLogDropdownAsync()
        {
            var excludeProgrammmeIds = _contentOptions.Value.ReportRunLogExcludeProgrammeIds?.ToList() ?? new List<Guid>();

            var data = (await _programmeManager.QueryAsync()).Include(a => a.ProgrammeGroup)
                .Where(a => !a.Disabled)
                .Where(a => excludeProgrammmeIds == null || excludeProgrammmeIds.Count() == 0 || !a.ProgrammeGroupId.HasValue || !excludeProgrammmeIds.Contains(a.ProgrammeGroupId.Value))
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.Name, Group = m.ProgrammeGroup != null ? m.ProgrammeGroup.Name : " " }).OrderBy(item => item.Name)
            .ToList();
            return data;

        }


        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetProgrammeGroupsRunLogDropdownAsync()
        {
            var excludeProgrammmeIds = _contentOptions.Value.ReportRunLogExcludeProgrammeIds?.ToList() ?? new List<Guid>();

            var data = (await _programmeGroupManager.QueryAsync())
                .Where(a => !a.Disabled)
                .Where(a => excludeProgrammmeIds == null || excludeProgrammmeIds.Count() == 0 || !excludeProgrammmeIds.Contains(a.Id))
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.Name }).OrderBy(item => item.Name)
            .ToList();
            return data;

        }

    }
}
