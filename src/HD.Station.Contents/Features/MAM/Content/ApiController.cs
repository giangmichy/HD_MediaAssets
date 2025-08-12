using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HD.AspNetCore.Authorization;
using HD.Data;
using HD.Station.Common.States;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.Contents.Features.MAM.Contents.Models;
using HD.Station.Contents.Models;
using HD.Station.Contents.Stores;
using HD.Station.Contents.ViewServices;
using HD.Station.HumanResource;
using HD.Station.Jobs;
using HD.Station.Jobs.Stores;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Models;
using HD.Station.MediaAssets.Services;
using HD.Station.MediaAssets.Stores;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Station.Upload.Abstractions;
using HD.Station.Upload.Models;
using HD.Workflow;
using HD.Workflow.Core;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Rename;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents.Features.MAM.Contents
{
    //[AllowAuthenticated]
    [Area("MAM")]
    public class ApiController : Controller
    {
        private IContentsManager _contentsManager;
        private IContentStore _contentStore;
        private IProgrammeWorkflowStore _programmeWorkflowStore;
        private IWorkflowService _workflowService;
        private IWorkflowDiagramStore _diagramStore;
        private IProgrammeStore _programmeStore;

        private IProgrammeGroupStore _programmeGroupStore;

        private IContentEpisodeManager _contentEpisodeManager;
        private IOTTManager _oTTManager;
        private IContentTagsManager _contentTagsManager;

        private ISecurityGroupStore<Groups, Users, Roles> _groupStore;


        private ServiceManager _serviceManager;

        private IStateProvider _stateProvider;

        private AssetManager _assetManager;
        private ILogger _logger;
        private IContentApprovalStore _approvalStore;
        ContentOptions _options;

        public ApiController(IContentsManager contentsManager, IServiceProvider serviceProvider,
            IContentStore contentStore, IWorkflowService workflowService,
            IProgrammeWorkflowStore programmeWorkflowStore,
            IWorkflowDiagramStore diagramStore,
            IProgrammeStore programmeManager,
            IContentEpisodeManager contentEpisodeManager,
            IOTTManager oTTManager,
            IContentTagsManager contentTagsManager,
            IProgrammeGroupStore programmeGroupStore,
            IContentApprovalStore approvalStore,
            IOptionsSnapshot<ContentOptions> options,
            ISecurityGroupStore<Groups, Users, Roles> groupStore,
            IResourceAuthorizationService resourceAuthorization
            , AssetManager assetManager
            , ILogger<ApiController> logger
            )
        {
            _contentsManager = contentsManager;
            _serviceManager = serviceProvider.GetService<ServiceManager>();
            _contentStore = contentStore;
            _programmeWorkflowStore = programmeWorkflowStore;
            _workflowService = workflowService;
            _programmeStore = programmeManager;
            _diagramStore = diagramStore;
            _contentEpisodeManager = contentEpisodeManager;
            _oTTManager = oTTManager;
            _contentTagsManager = contentTagsManager;
            _stateProvider = serviceProvider.GetService<IStateProvider<AssetMaterialModel>>();
            _assetManager = assetManager;
            _logger = logger;
            _approvalStore = approvalStore;
            _options = options.Value;
            _groupStore = groupStore;
            _programmeGroupStore = programmeGroupStore;

        }
        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> DeletePermanentlyAsync(Guid id, bool deleteAssetPermanently = false, bool force = false)
        {
            var state = await _contentsManager.DeletePermanentlyAsync(id, deleteAssetPermanently);
            return Json(state);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetContentAsync(Guid id)
        {
            try
            {
                var rs = await _contentStore.FindAsync(c => c.Id == id);

                return Json((OperationResult.Success, rs));
            }
            catch (Exception ex)
            {
                return Json((OperationResult.Failed(null, ex.StackTrace), new Content()));
            }
        }
        [HttpGet]
        public async Task<IActionResult> SearchContentAsync(string filterText, int skip = 0, int take = 20)
        {
            try
            {
                var contents = (await _contentsManager.QueryAsync())
                    .Where(a => filterText == null || a.Name.Contains(filterText) || a.Code.Contains(filterText))
                    .OrderByDescending(a => a.CreatedDate)
                    .Skip(skip)
                    .Take(take)
                    .ToList();

                return Json(contents);
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> QueryAsync([DataSourceRequest] DataSourceRequest request
            , [FromServices] IContentSubjectStore contentSubjectStore
            , [FromServices] IContentActiveAssetStore activeAssetStore
            , [FromServices] IOptionsSnapshot<ContentOptions> contentOptionsSnapshot
            , string filterText
           , string materialStatus
           , FilterModel filterModel
           , ContentFilterProfile filterVal = ContentFilterProfile.None
           , DateTimeOffset? createdDate = null, DateTimeOffset? broadcastDate = null
           , DateTimeOffset? startDate = null, DateTimeOffset? endDate = null
           , DateTimeOffset? startBroadcastDate = null, DateTimeOffset? endBroadcastDate = null
           , Guid[] subjectIds = null
           , Guid[] programmeIds = null
           , Guid[] departmentIds = null
           , Guid[] assetTypeIds = null
           )
        {
            try
            {
                if (request.PageSize == 0)
                {
                    request.PageSize = 50;
                }
                request.PageSize = Math.Min(request.PageSize, 100);
                if (filterModel != null && string.IsNullOrEmpty(filterModel.SearchText))
                {
                    filterModel.SearchText = filterText;
                }
                var checkMaterialFilterable = filterVal.Equals(ContentFilterProfile.None) && !string.IsNullOrEmpty(materialStatus) && EnumUtil.GetValues<ContentFilterProfile>().Any(a => a.StringValue().Equals(materialStatus));
                if (checkMaterialFilterable)
                {
                    filterVal = (ContentFilterProfile)Enum.Parse(typeof(ContentFilterProfile), materialStatus);
                }
                var contents = await _contentsManager.GetQueryByFilterProfileAsync(filterVal, filterModel, materialStatus, assetTypeIds, null);
                if (contents == null)
                {
                    return Json(new List<Content>());
                }
                if (createdDate.HasValue)
                {
                    contents = contents.Where(a => a.CreatedDate.Date == createdDate.Value.Date);
                }
                else if (startDate.HasValue)
                {
                    contents = contents.Where(a => a.CreatedDate.Date >= startDate.Value.Date && a.CreatedDate.Date <= endDate.Value.Date);
                }
                if (broadcastDate.HasValue)
                {
                    contents = contents.Where(a => a.BroadcastDate.Value.Date == broadcastDate.Value.Date);
                }
                else if (startBroadcastDate.HasValue)
                {
                    contents = contents.Where(a => a.BroadcastDate.Value.Date >= startBroadcastDate.Value.Date && a.BroadcastDate.Value.Date <= endBroadcastDate.Value.Date);
                }
                var episodes = (await _contentEpisodeManager.GetInfoContentEpisode());

                var vm = from c in contents
                         join ce in episodes on c.Id equals ce.Id into temp
                         from e in temp.DefaultIfEmpty()
                         join cp in _programmeStore.Query() on c.ProgrammeId equals cp.Id into cpjoin
                         from p in cpjoin.DefaultIfEmpty()
                         select new ContentApiVM
                         {
                             Id = c.Id,
                             Name = c.Name,
                             Code = c.Code,
                             Description = c.Description,
                             ContentTypeId = c.ContentTypeId,
                             ContentTypeName = c.ContentType.Name ?? "",
                             ProgrammeName = p.Name ?? "",
                             ProgrammeId = c.ProgrammeId,
                             Archived = c.Archived,
                             Duration = c.Duration,
                             Status = c.Status,
                             Revision = c.Revision,
                             OUId = c.OUId,
                             Group = c.Group,
                             CreatedUser = c.CreatedUser,
                             ModifiedUser = c.ModifiedUser,
                             CreatedDate = c.CreatedDate,
                             BroadcastDate = c.BroadcastDate,
                             ContentEpisode = (e != null) ? new ContentEpisodeViewModel
                             {
                                 Id = e.Id,
                                 ContentSeriesId = e.ContentSeriesId,
                                 EpisodeNumber = e.EpisodeNumber,
                                 RunsCount = e.EpisodeNumber,
                                 TitleEN = e.TitleEN,
                                 TitleVI = e.TitleVI,
                                 SubtitleEN = e.SubtitleEN,
                                 SubtitleVI = e.SubtitleVI,
                                 SummaryVI = e.SummaryVI,
                                 ShortSummaryVI = e.ShortSummaryVI,
                                 Director = e.Director,
                                 Cast = e.Cast

                             } : null,
                             IsLive = c.IsLive,
                             MaterialStatus = (_stateProvider != null) ? string.IsNullOrEmpty(new ContentMaterialModel(c).MaterialStatus) ? ""
                                    : (new ContentMaterialModel(c).MaterialStatus.Equals("Cancelled")) ? "" : new ContentMaterialModel(c).MaterialStatus
                                    : ""
                                    ,
                             SerializedProperties = c.SerializedProperties,
                             //Subjects = c.ContentSubjects.Select(cs => cs.Subject).ToArray()
                             NowShowing = p.NowShowing
                         };


                if ((request?.Filters?.Count ?? 0) > 0)
                {
                    request.Filters.ExcludeMember("SubjectsName");
                    request.Filters.ExcludeMember("ProgrammeName");
                    request.Filters.ExcludeMember("MaterialStatus");
                }

                if (subjectIds.Length > 0)
                {
                    vm = vm.Where(content => contentSubjectStore.Query()
                                                    .Any(cs => cs.ContentId == content.Id && subjectIds.Contains(cs.SubjectId)));
                }
                if (programmeIds.Length > 0)
                {
                    vm = vm.Where(content => programmeIds.Contains(content.ProgrammeId));
                }
                if (departmentIds.Length > 0)
                {

                    vm = vm.Where(content => departmentIds.Contains(content.OUId.Value));
                }

                var dataSourceResult = await vm
                                               .ToDataSourceResultAsync(request);

                if (dataSourceResult.Data is IEnumerable<ContentApiVM> data)
                {
                    try
                    {
                        var Options = contentOptionsSnapshot.Value;
                        var assetTypeFinal = Options?.AssetTypes?.Final ?? Guid.Empty;
                        if (assetTypeFinal == Guid.Empty)
                        {
                            _logger.LogWarning("Missing config for AssetOptions.AssetTypes(.Final)");
                        }
                        var contentIds = data.Select(c => c.Id);

                        var activeAssets = (await activeAssetStore.FindAllAsync(a =>
                            contentIds.Contains(a.ContentId)
                            && a.AssetTypeId == assetTypeFinal
                            && (a.ActiveAsset.Status == MediaStatus.Online || a.ActiveAsset.Status == MediaStatus.Offline)
                        )).Select(a => a.ActiveAsset);

                        var contentSubjects = contentSubjectStore.Query()
                            .Where(cs => contentIds.Contains(cs.ContentId)).ToList();

                        var contentApprovals = (await _approvalStore.FindAllAsync(ca => contentIds.Contains(ca.ContentId.Value) && (_options.RTBIds == null || _options.RTBIds.Contains(ca.ActivityId.Value)))).OrderByDescending(ca => ca.CreatedDate);


                        dataSourceResult.Data = data.Select(c =>
                        {
                            var asset = activeAssets.FirstOrDefault(a => a.ContentId == c.Id);
                            var contentApproval = contentApprovals.FirstOrDefault(a => a.ContentId == c.Id);
                            c.PackageSize = asset?.PackageSize ?? 0;
                            c.HasActiveAsset = asset != null;
                            c.Subjects = contentSubjects.Where(cs => cs.ContentId == c.Id).Select(cs => cs.Subject).ToArray();
                            if (contentApproval != null)
                            {
                                c.Approved = contentApproval.State == TaskState.Succeeded ? true : false;
                                c.Approver = contentApproval.CreatedUser;
                                c.ApproveComment = contentApproval.Note;
                            }
                            return c;
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Get queried content's active assets failed {ex.Message}");
                        _logger.LogTrace(ex, "Get queried content's active assets failed");
                    }
                }
                return Json(dataSourceResult);
            }
            catch (Exception ex)
            {
                return Json(new DataSourceResult() { Data = null, Total = 0, Errors = ex.Message });
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> CreateContentAsync([FromBody]ContentCreateViewModel content)
        {
            if (ModelState.IsValid)
            {
                var (state, model) = await _contentsManager.CreateAsync(content.ToModel());
                if (state.Succeeded && content.WorkflowId != Guid.Empty)
                {
                    var wfState = await _workflowService.WorkflowAttachAsync(model.Id, content.WorkflowId);
                    var rs = new OperationResult { Message = wfState.Message }.OperationSucceeded();
                    rs.Data = model;
                    return Json(rs);
                }
                else
                {
                    if (state.Succeeded)
                    {
                        state.Data = model;
                    }
                    return Json(state.ToJsonSafetyResult());
                }
            }
            else
            {
                var rs = OperationResult.Failed(null, "Content is invalid");
                rs.Data = ModelState;
                return Json(rs);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> GetProgrammeAsync(Guid id)
        {
            try
            {
                var p = await _programmeStore.ReadByIdAsync(id);
                if (p != null)
                {
                    var wfs = await _programmeWorkflowStore.FindAllAsync(pw => pw.ProgrammeId == p.Id);
                    p.ProgrammeWorkflows = wfs.Select(pw => { pw.Programme = null; return pw; }).ToArray();
                }
                return Json(new OperationResult { Data = p }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }

        [HttpGet]
        public async Task<IActionResult> FindProgrammeByCodeAsync(string code)
        {
            try
            {
                var p = await _programmeStore.FindAsync(e => e.Code == code);
                if (p != null)
                {
                    var wfs = await _programmeWorkflowStore.FindAllAsync(pw => pw.ProgrammeId == p.Id);
                    var usableWfs = await _diagramStore.FindAllAsync(w => wfs.Select(wf => wf.WorkflowDiagramId).Contains(w.Id) && !w.Disabled);
                    p.ProgrammeWorkflows = wfs.Where(w => usableWfs.Select(wf => wf.Id).Contains(w.WorkflowDiagramId))
                        .Select(pw => { pw.Programme = null; return pw; }).ToArray();
                }
                return Json(new OperationResult { Data = p }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }

        [HttpGet]
        public async Task<IActionResult> ContentExistByProgrammeAndNameAsync(Guid id, string name)
        {
            try
            {
                var exist = _contentStore.Query().Any(c => c.ProgrammeId == id && c.Name == name);
                return Json(new OperationResult { Data = exist }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());

            }
        }
        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> RunLogAsync(Guid id, DateTimeOffset dateTime, string channel, string issuer)
        {

            try
            {

                if (id == Guid.Empty)
                {
                    return Json(OperationResult.Failed(null, "Arg Id required and cannot be empty"));
                }
                if (dateTime == DateTimeOffset.MinValue)
                {
                    return Json(OperationResult.Failed(null, "Arg DateTime required and cannot be empty"));
                }
                if (string.IsNullOrEmpty(channel))
                {
                    return Json(OperationResult.Failed(null, "Arg Channel required and cannot be empty"));
                }
                var content = await _contentStore.ReadByIdAsync(id);
                if (content == null)
                {
                    throw new Exception("Content not found");
                }
                var lastRunCount = content.LastRun.HasValue ? (DateTimeOffset?)content.LastRun.Value.DateTime : null;
                if (lastRunCount == dateTime.DateTime)
                {
                    var sucessOp = new OperationResult { Data = content, Message = "Last run date of content already exists" };
                    sucessOp.OperationSucceeded();
                    return Json(sucessOp);
                };
                var state = await _contentsManager.AddRunLogAsync(new ContentRunLogs
                {
                    ContentId = id,
                    Code = content.Code,
                    DateTime = dateTime,
                    Channel = channel,
                    Issuer = issuer
                });

                _logger.LogDebug($"RunLogAsync {JsonConvert.SerializeObject(state)}");
                return Json(state.ToJsonSafetyResult());
            }
            catch (Exception ex)
            {
                _logger.LogTrace(ex, "Has error when set log");
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> RunLogJsonAsync([FromBody] ContentRunLogs logs)
        {

            if (logs.ContentId == Guid.Empty)
            {
                return Json(OperationResult.Failed(null, "Arg Id required and cannot be empty"));
            }
            if (logs.DateTime == DateTimeOffset.MinValue)
            {
                return Json(OperationResult.Failed(null, "Arg DateTime required and cannot be empty"));
            }
            if (string.IsNullOrEmpty(logs.Channel))
            {
                return Json(OperationResult.Failed(null, "Arg Channel required and cannot be empty"));
            }
            try
            {
                var content = await _contentStore.ReadByIdAsync(logs.ContentId);
                if (content == null)
                {
                    throw new Exception("Content not found");
                }

                var state = await _contentsManager.AddRunLogAsync(new ContentRunLogs
                {
                    ContentId = logs.ContentId,
                    Code = content.Code,
                    DateTime = logs.DateTime,
                    Channel = logs.Channel,
                    Issuer = logs.Issuer,
                    CorrelationId = logs.CorrelationId
                });

                return Json(state.ToJsonSafetyResult());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> UpdatePropertiesAsync(Guid id,IDictionary<string, string> options)
        {

            if (id == Guid.Empty)
            {
                return Json(OperationResult.Failed(null, "Arg Id required and cannot be empty"));
            }

            try
            {
                var content = await _contentStore.ReadByIdAsync(id);
                if (content == null)
                {
                    throw new Exception("Content not found");
                }
                if (options != null)
                {
                    var state = await _contentStore.UpdatePropertiesAsync(id, options.ToDictionary(kv => kv.Key, kv => (object)kv.Value));


                    return Json(state.ToJsonSafetyResult());
                }
                else
                {
                    return Json(OperationResult.Failed(null, "Arg Options required and cannot be empty"));
                }
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }
        //private async Task<bool> IsKnownServiceAsync()
        //{
        //    var serviceId = HttpContext.Request.Headers.ContainsKey("X-ServiceId") ? HttpContext.Request.Headers["X-ServiceId"].ToString() : null;

        //    if (_serviceManager == null || serviceId == null || !Guid.TryParse(serviceId, out Guid guid))
        //    {
        //        return false;
        //    }

        //    var (serviceState, service) = await _serviceManager.ReadByIdAsync(guid);
        //    if (serviceState.Succeeded && service != null && !service.Disabled)
        //    {
        //        return true;
        //    }

        //    return false;
        //}

        [HttpPost]
        public IActionResult Test([FromRoute] Guid id, [FromForm] Content model)
        {
            return Json((id, model));
        }

         
        /// <summary>
        /// Content Episode + OTT
        /// </summary>
        /// <returns></returns>
        [AllowAnonymous]
        public async Task<IActionResult> GetContentMetadataAsync(Guid id)
        {
            if (id.Equals(Guid.Empty)) return Json(new { Succeeded = false, Data = "", Exception = new Exception($"Parameter cannot be null: {nameof(id)}") });
            try
            {
                var (state, md) = await _contentsManager.GetByIdAsync(id);
                if (state.Succeeded)
                {
                    if (md != null)
                    {
                        var message = "";
                        var ContentEpisode = new ContentEpisodeViewModel();
                        var OTT = new OTT();
                        var (stateE, contentEpisodeR) = await _contentEpisodeManager.GetByIdAsync(id);

                        if (!stateE.Succeeded)
                        {
                            message += " ContentEpisode: " + stateE.Message;
                        }
                        else
                        {
                            ContentEpisode = new ContentEpisodeViewModel
                            {
                                Id = contentEpisodeR.Id,
                                ContentSeriesId = contentEpisodeR.ContentSeriesId,
                                EpisodeNumber = contentEpisodeR.EpisodeNumber,
                                RunsCount = contentEpisodeR.RunsCount,
                                TitleEN = contentEpisodeR.TitleEN,
                                TitleVI = contentEpisodeR.TitleVI,
                                SubtitleEN = contentEpisodeR.SubtitleEN,
                                SubtitleVI = contentEpisodeR.SubtitleVI,
                                SummaryEN = contentEpisodeR.SummaryEN,
                                SummaryVI = contentEpisodeR.SummaryVI,
                                ShortSummaryEN = contentEpisodeR.ShortSummaryEN,
                                ShortSummaryVI = contentEpisodeR.ShortSummaryVI,
                                Director = contentEpisodeR.Director,
                                Cast = contentEpisodeR.Cast
                            };
                        }
                        var (stateO, ottR) = await _oTTManager.GetByIdAsync(id);
                        if (!stateO.Succeeded)
                        {
                            message += " OTT: " + stateO.Message;
                        }
                        else
                        {
                            OTT = ottR;
                        }
                        var result = new
                        {
                            ContentEpisode = ContentEpisode,
                            OTT = OTT
                        };
                        return Json(result);
                    }
                    return Json(new { Succeeded = true, Data = "", Exception = new Exception("Content is null") });
                }
                return Json(new { Succeeded = false, Data = "", Exception = state.Exception });
            }
            catch (Exception ex)
            {
                return Json(new { Succeeded = false, Data = "", Exception = ex });
            }
        }

        [AllowKnownService]
        [HttpPost]
        /// <summary>
        /// Return result after handle job in action update material status
        /// </summary>
        /// <param name="requesterId"></param>
        /// <param name="requesterType"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public async Task<IActionResult> ArchiveReportAsync(Guid requesterId, int requesterType, JobState state)
        {

            try
            {
                if (requesterId.Equals(Guid.Empty)) return Json(OperationResult.Failed(null, $"RequesterId - {requesterId} invalid"));
                _logger.LogDebug("[ArchiveReportAsync] requesterId={0} & requesterType={1} & JobState={2}", requesterId, requesterType, state);
                var materialStatus = state == JobState.Succeeded ? "Archived" : "ArchivingError";
                if (_stateProvider != null)
                {
                    var materialStateNode = await _stateProvider.GetStateAsync(nameof(AssetMaterialModel.MaterialStatus), materialStatus);
                    if (materialStateNode.state == null)
                    {
                        return Json(OperationResult.Failed(null, $"State - {state.StringValue()} & material status : {materialStatus} not found"));
                    }
                    if (requesterType == 2)
                    {
                        var (aResult, asset) = await _assetManager.GetByIdAsync(requesterId);
                        if (aResult.Succeeded && asset != null)
                        {
                            var update = await _assetManager.UpdateMaterialStatusAsync(asset, materialStatus);
                            if (update.Succeeded && asset.ContentId.HasValue)
                            {
                                var (cResult, content) = await _contentsManager.GetByIdAsync(asset.ContentId.Value);
                                if (cResult.Succeeded && content != null)
                                {
                                    if (state == JobState.Succeeded) content.Archived = true; ///Content archived
                                    await _contentsManager.UpdateMaterialStatusAsync(content, materialStatus);
                                }
                            }
                            return Json(update.ToJsonSafetyResult());
                        }
                        return Json(OperationResult.Failed(null, aResult.Succeeded ? "Asset is null" : aResult.Message).ToJsonSafetyResult());
                    }
                    else if (requesterType == 1)
                    {
                        var (cResult, content) = await _contentsManager.GetByIdAsync(requesterId);
                        if (cResult.Succeeded && content != null)
                        {
                            if (state == JobState.Succeeded) content.Archived = true; ///Content archived
                            var update = await _contentsManager.UpdateMaterialStatusAsync(content, materialStatus);
                            return Json(update.ToJsonSafetyResult());
                        }
                        return Json(OperationResult.Failed(null, cResult.Succeeded ? "Content is null" : cResult.Message).ToJsonSafetyResult());
                    }
                }
                else
                {
                    return Json(OperationResult.Failed(null, "Not supported yet"));
                }
                return Json(OperationResult.Failed(null, $"RequesterType - {requesterType} invalid").ToJsonSafetyResult());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }

        [HttpPost]
        [AllowKnownService]
        public async Task<IActionResult> SetThumbnailAssetAsync(Guid id, Guid assetId)
        {

            if (id == Guid.Empty)
            {
                return Json(OperationResult.Failed(null, "Arg Id required and cannot be empty"));
            }

            var manager = HttpContext.RequestServices.GetService<IContentsManager>();
            var rs = await manager.SetThumbnailAssetIdAsync(id, assetId);
            return Json(rs.ToJsonSafetyResult());
        }
        [HttpGet]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> GetDepartmentsAsync()
        {
            try
            {

                var departments = _groupStore.Query()
                .Where(g => !g.Disabled)
                .Where(g => g.OULevel == OULevel.Department.IntValue())
                .OrderBy(g => g.Name)
                  .OrderBy(g => g.Name);
                return Json(new OperationResult { Data = departments }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }
        [HttpGet]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> GetProgrammesAsync()
        {
            try
            {
                var data = _programmeStore.Query();

                return Json(new OperationResult { Data = data }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }
        [HttpGet]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> GetSubjectsAsync([FromServices] ISubjectManager subjectManager)
        {
            try
            {
                var subjects = subjectManager.GetAllAsync().Result
             .Where(e => !e.Disabled)
             .OrderBy(e => e.Name)
             .ToList();
                return Json(new OperationResult { Data = subjects }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> GetProgrammeGroupByIdAsync(Guid id)
        {
            try
            {
                var data = await _programmeGroupStore.ReadByIdAsync(id);

                return Json(new OperationResult { Data = data }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex).ToJsonSafetyResult());
            }
        }

        [HttpGet]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> GetProgrammmeGroupNameAsync(Guid contentId)
        {
            var (status,content) = await _contentsManager.ReadByIdAsync(contentId);
            if (status.Succeeded)
            {
                if (content!= null)
                {
                    var programmeId=content.ProgrammeId;
                    var programme= await _programmeStore.ReadByIdAsync(programmeId);
                    if (programme != null && programme.ProgrammeGroupId.HasValue)
                    {
                        var programmeGroupName = (await _programmeGroupStore.FindAllAsync(m => m.Id == programme.ProgrammeGroupId.Value));

                        if (programmeGroupName.Any())
                        {
                            return Content(programmeGroupName.FirstOrDefault().Name);
                        }

                        

                    }

                }
            }
            return Content("");
        }

        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> SyncVodDataAsync(Guid contentId)
        {
            if (contentId == Guid.Empty)
            {
                return NotFound();
            }
            var result = _contentStore.AddVodSyncDataAsync(contentId);
             return Ok();
        }
        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> UpdateAssetStatusAsync([FromServices] IAssetDeletedStore assetDeletedStore, [FromServices] IJobStore jobStore, Guid assetId, MediaStatus status, Guid jobId, string option = "Archived")
        {
            var (state, asset) = await _assetManager.GetAsync(assetId);
            try
            {
                if (state.Succeeded)
                {
                    asset.Status = status;

                   // var (contentState, content) = await _contentsManager.GetAsync(asset.ContentId.Value);
                    //if (contentState.Succeeded)
                    //{
                    //    if (option == "Archived")
                    //    {
                    //        var lTOID = content.Properties["LTO"];

                    //        if ((lTOID != null && lTOID.ToString() != "") || !asset.Archived)
                    //        {
                    //            asset.Status = MediaStatus.Invalid;
                    //        }

                    //    }

                    //}
                    var rs = await _assetManager.UpdateAsync(asset);
                    var assetDelete = new HD.Station.Contents.Data.AssetDeleted();
                    if (jobId != Guid.Empty)
                    {
                        var (job, jobLog) = await jobStore.GetJobAsync(jobId);
                        if (job != null)
                        {
                            assetDelete.ContentId = asset.ContentId;
                            assetDelete.Name = asset.Name;
                            assetDelete.AssetTypeId = asset.AssetTypeId;
                            assetDelete.FileName = asset.FileName;
                            assetDelete.FileType = asset.FileType;
                            assetDelete.OriginFileName = asset.OriginFileName;
                            assetDelete.PackageSize = asset.PackageSize;
                            assetDelete.UploadedDate = asset.UploadedDate;
                            assetDelete.ReferenceAssetId = asset.ReferenceAssetId;
                            assetDelete.Status = asset.Status;
                            assetDelete.RemovedDate = job.CreatedDate;
                            assetDelete.RemovedUser = job.CreatedUser ?? option;
                            assetDelete.LastModified = DateTimeOffset.Now;
                            assetDelete.Properties = "[]";



                        }
                        var (assetDeletedState, assetDeleted) = await assetDeletedStore.AddAsync(assetDelete);
                        return Json(new {state=assetDeletedState ,asset= assetDeleted });

                    }
                    else
                    {
                        return Json("Job not found");
                    }

                   
                }
                return Json(state.Exception);
            }
            catch(Exception ex)
            {
                return Json(ex);
            }
            
            
        }
        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> AddLogAsync(Guid contentId, string name, string? description, string? user, DateTimeOffset? date, [FromServices] IContentLogManager contentLogManager)
        {
            var content = await _contentStore.ReadByIdAsync(contentId);
            if (content == null)
            {
                return Json(OperationResult.Failed(null, "Content Not found"));
            }
            var contentLog = new ContentLog
            {
                ContentId = contentId,
                CreatedDate = date ?? DateTimeOffset.Now,
                Description = description,
                User = user,
                Name = name
            };
            var (state, log) = await contentLogManager.AddAsync(contentLog);
            if (state.Succeeded)
            {
                return Json(new OperationResult
                {
                    Data = log
                }.OperationSucceeded());
            }
            else
            {
                return Json(state.ToJsonSafetyResult());
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> AddContentLogAsync(Guid contentId, string name, string? description, string userName, DateTimeOffset? date
            ,string? properties, [FromServices] IContentLogManager contentLogManager, [FromServices] INotificationService notificationService)
        {
            var content = await _contentStore.ReadByIdAsync(contentId);
            if (content == null)
            {
                return Json(OperationResult.Failed(null, "Content Not found"));
            }
            if (string.IsNullOrEmpty(name))
            {
                return Json(OperationResult.Failed(null, "Name is required"));
            }

            if (string.IsNullOrEmpty(userName))
            {
                return Json(OperationResult.Failed(null, "User is required"));
            }

            var contentLog = new ContentLog
            {
                ContentId = contentId,
                CreatedDate = date ?? DateTimeOffset.Now,
                Description = description,
                User = userName,
                Name = name
            };
            var (state, log) = await contentLogManager.AddAsync(contentLog);
            if (state.Succeeded)
            {
                try
                {
                    var notic = new ContentLogNoticeEvent { Name = contentLog.Name, ContentId = contentId, Description = description, User = userName };
                    var notice = await notificationService.NoticeAsync(log, notic);
                }catch (Exception ex)
                {
                    _logger.LogError(ex, "[AddContentLog] Error when send content log notice");
                }
                return Json(new OperationResult
                {
                    Data = log
                }.OperationSucceeded());
            }
            else
            {
                return Json(state.ToJsonSafetyResult());
            }
        }
        [HttpGet]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> GenerateFileNameAsync(Guid contentId, string pattern, string fileName, string dateFormat = "yyyy_MM")
        {
            try
            {
                var content = await _contentStore.ReadByIdAsync(contentId);
                if (content == null)
                {
                    return Content(fileName);
                }
                var program = (content?.Programme?.Code?.ToValidFileNameWithSpace() ?? "UnkProgram").ToValidFileNameWithSpace();
                var code = content?.Code.ToValidFileNameWithSpace();
                var name = content?.Name.ToValidFileNameWithSpace();
                var group = content?.Group?.Name.ToValidFileNameWithSpace() ?? "UnkGroup";

                var now = DateTime.Now.ToString(dateFormat);
                var broadcastDate = content?.BroadcastDate?.ToString(dateFormat);
                var createdDate = content?.CreatedDate.ToString(dateFormat);

                var originalPath = Path.GetDirectoryName(fileName)?.ToValidFileNameWithSpace() ?? "";
                var clientFileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName).ToValidFileNameWithSpace();
                var ext = Path.GetExtension(fileName);
                var dict = new Dictionary<string, string?>() {
                { "programCode", program },
                { "contentCode", code },
                { "contentName", name },
                { "contentGroup", group },
                { "uploadDate", now },
                { "broadcastDate", broadcastDate },
                { "createdDate", createdDate },
                { "originalPath", originalPath },
                { "clientFileName", clientFileNameWithoutExt },
                { "ext", ext }
            };

                try
                {
                    var propContent = JsonConvert.DeserializeObject<JObject>(content.SerializedProperties);
                    foreach (var p in propContent.Properties())
                    {
                        if (dict[p.Name] == null) dict[p.Name] = p.Value.ToString();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error when deserialize content properties");
                }

                fileName = string.IsNullOrEmpty(pattern)
                    ? fileName
                    : FileNameHepler.BuildFileName(pattern, dict);

                return Content(fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error when generate file name");
                return Content(fileName);
            }
        }

        #region Tags
        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> AddTagAsync(Guid id, string tag)
        {
            var rs = await _contentTagsManager.HashTagsAsync(new List<Guid> { id }, new HashTag { Title = tag });
            return Json(rs);
        }

        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> UnTagAsync(Guid id, string tag)
        {
            var rs = await _contentTagsManager.UnHashTagsAsync(true, new List<Guid> { id }, new HashTag { Title = tag });
            return Json(rs);
        }

        [HttpGet]
        //[AllowAuthenticated]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> ContentTagsAsync(Guid id, bool editable = true)
        {
            ViewData["ContentId"] = id;
            ViewData["Editable"] = editable;
            var (state, tags) = await _contentTagsManager.GetContentHasTagsAsync(id);
            if (state.Succeeded)
            {
                //return PartialView("_ContentsTagsPartial", tags);
                return Json(tags);
            }
            return Json(new List<HashTag>());
        }

        [HttpPost]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> ContentTagsBatchAsync(List<Guid> ids)
        {
            var result = new Dictionary<Guid, List<HashTag>>();
            foreach (var id in ids)
            {
                var (state, tags) = await _contentTagsManager.GetContentHasTagsAsync(id);
                result[id] = state.Succeeded ? tags.ToList() : new List<HashTag>();
            }
            return Json(result);
        }

        #endregion


        [HttpGet]
        [AllowAnonymous]
        [AllowKnownService]
        public async Task<IActionResult> GetContentAssetsAsync([FromServices] IContentActiveAssetStore activeAssetStore, [FromServices] IMediaAssetService mediaAssetService,
            Guid id, IEnumerable<Guid> assetTypeIds, IEnumerable<Guid> exceptAssetTypeIds, Guid? accessZoneId,
            int take = 100, int skip = 0, bool includeActiveAsset = false, bool includeAssetParent = false
            )
        {
            try
            {
                var anyAssetType = !assetTypeIds.Any();
                var notExcept = !exceptAssetTypeIds.Any();
                var activeAssetIds = new List<Guid>();
                if (includeActiveAsset)
                {
                    activeAssetIds = activeAssetStore.Query().Where(a => a.ContentId == id).Select(a => a.ActiveAssetId).ToList();
                }

                var (Count, Data) = await mediaAssetService.FindAllWithLocationAsync(a => a.ContentId == id
                    && (anyAssetType || !a.AssetTypeId.HasValue || assetTypeIds.Contains(a.AssetTypeId.Value))
                    && (notExcept || (a.AssetTypeId.HasValue && !exceptAssetTypeIds.Contains(a.AssetTypeId.Value))

                    ), accessZoneId, take, skip, true);

                if (includeActiveAsset)
                {
                    Data = Data.Where(a => activeAssetIds.Contains(a.Id));
                }

                if (includeAssetParent)
                {
                    var hasAssetTypeIds = Data.Select(a => a.AssetTypeId).ToArray();
                    //get asset in parent if not exists in current content
                    var contentParent = await _contentStore.ReadByIdAsync(id);
                    var contentParentId = contentParent?.ParentId;
                    if (contentParentId.HasValue)
                    {
                        //get assetTypeId not exists in assetTypeIds

                        var assetTypeIdsOther = assetTypeIds.Where(at => !hasAssetTypeIds.Contains(at))
                            .ToArray();
                        if (assetTypeIdsOther.Any())
                        {
                            var (countParent, parentAssets) = await mediaAssetService.FindAllWithLocationAsync(a => a.ContentId == contentParentId.Value
                                && (anyAssetType || !a.AssetTypeId.HasValue || assetTypeIdsOther.Contains(a.AssetTypeId.Value))
                                && (notExcept || (a.AssetTypeId.HasValue && !exceptAssetTypeIds.Contains(a.AssetTypeId.Value))
                                ), accessZoneId, take, skip, true);
                            Data = Data.Concat(parentAssets);
                            if (includeActiveAsset)
                            {
                                activeAssetIds = activeAssetStore.Query().Where(a => a.ContentId == contentParentId.Value).Select(a => a.ActiveAssetId).ToList();
                                Data = Data.Where(a => activeAssetIds.Contains(a.Id));

                            }

                        }

                    }

                }

                return Json(new { Data.ToList().Count, Data, Take = take, Skip = skip, Succeeded = true });
            }catch(Exception ex)
            {
                return Json(new
                {
                    Succeeded = false,
                    Message = ex.Message,
                    Data = new List<AssetViewModel>()
                });
            }
        }

    }
}
