using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.AspNetCore.Mvc;
using HD.Station.Common.States;
using HD.Station.Contents.Features.MAM.Contents.Models;
using HD.Station.Contents.Models;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Models;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Station.Security.Services;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace HD.Station.Contents.Features.MAM.Contents
{
    [Area("MAM")]
    public class ContentMaterialController : MAMController
    {
        private readonly ILogger _logger;
        private readonly ContentOptions _options;
        private readonly IResourceAuthorizationService _resourceAuthorization;
        private INotificationService _notificationService;
        private readonly IStateProvider _stateProvider;
        private readonly IOptionsSnapshot<AssetOptions> _assetOptionsSnapshot;
        private readonly IProgrammeManager _programmeManager;
        private readonly IContentsManager _contentManager;
        private AssetOptions AssetOptions => _assetOptionsSnapshot.Value;
        private readonly IMediaAssetService _mediaAssetService;
        private readonly IAssetStore _assetStore;
        public ContentMaterialController(
            ILogger<ContentController> logger,
            IOptions<ContentOptions> options,
            IServiceProvider serviceProvider,
            INotificationService notificationService,
            IOptionsSnapshot<AssetOptions> assetOptionsSnapshot,
            IProgrammeManager programmeStore,
            IContentsManager contentService,
            IMediaAssetService mediaAssetService,
            IAssetStore assetStore
            )
        {
            _logger = logger;
            _options = options.Value;
            _resourceAuthorization = serviceProvider.GetService<IResourceAuthorizationService>();
            _stateProvider = serviceProvider.GetService<IStateProvider<AssetMaterialModel>>();
            _notificationService = notificationService;
            _assetOptionsSnapshot = assetOptionsSnapshot;
            _programmeManager = programmeStore;
            _contentManager = contentService;
            _mediaAssetService = mediaAssetService;
            _assetStore = assetStore;
        }
        [HttpGet]
        [Permission("MaterialStatistical")]
        public async Task<IActionResult> IndexAsync()
        {
            var timerFilters = new List<SelectListItem>()
            {
                new SelectListItem(){ Text = "Today", Value = "0" },
                new SelectListItem(){ Text = "Last 1 days", Value = "1" },
                new SelectListItem(){ Text = "Last 7 days", Value = "7" },
                new SelectListItem(){ Text = "Last 30 days", Value = "30" },
                new SelectListItem(){ Text = "About", Value = null },
            };
            ViewBag.TimerFilters = timerFilters;
            return View();
        }

        [HttpGet]
        [Permission("MaterialStatistical")]
        public async Task<IActionResult> MaterialStatisticalAsync(string layout, Guid? programmeId = null, Guid? userId = null)
        {
            if (_stateProvider == null) return NotFound();
            ViewBag.Layout = layout;
            var materialStatus = await _stateProvider.GetStatesAsync(nameof(AssetMaterialModel.MaterialStatus));
            if (materialStatus.Any())
            {
                var materialStatusModel = materialStatus.Select(a => new MaterialStatusViewModel(a) { }).ToList();
                ViewBag.MaterialStatus = materialStatusModel;
                var contentMaterialAction = _assetOptionsSnapshot?.Value?.MaterialOptions.ContentAction ?? new string[] { };
                ViewBag.ContentMaterialAction = materialStatus.Where(a => contentMaterialAction.Contains(a.Name)).Select(a => new MaterialStatusViewModel(a) { }).ToList();
                var materialStatusFilterOption = _assetOptionsSnapshot.Value.MaterialOptions?.MaterialStatusFilter;
                if (materialStatusFilterOption?.Any() ?? false)
                {
                    ViewBag.MaterialStatusFilter = materialStatusModel.Where(a => materialStatusFilterOption.Contains(a.Name)).ToList();
                }
            }
            ViewBag.User = new ContentUserInfoPart() { Id = new Guid(User.GetIdentifier()), UserName = User.GetName() };
            var programmes = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false).OrderBy(a => a.Name)
                .ToList();
            ViewBag.Programmes = programmes;
            ViewBag.MaterialForContent = _assetOptionsSnapshot.Value.MaterialOptions?.MaterialForContent ?? false;
            return View();
        }

        [HttpPost]
        [Permission("UpdateMaterialStatus")]
        public async Task<IActionResult> RequestForMaterialAsync(Guid id, string state)
        {
            try
            {
                var (cResult, content) = await _contentManager.ReadByIdAsync(id);
                if (_stateProvider != null)
                {
                    var states = await _stateProvider.GetNextStatesAsync(nameof(AssetMaterialModel.MaterialStatus), state);
                    if (cResult.Succeeded)
                    {
                        if (content != null)
                        {
                            var contentMaterial = new ContentMaterialModel(content);
                            var contentMaterialAction = _assetOptionsSnapshot?.Value?.MaterialOptions.ContentAction ?? new string[] { };
                            if (contentMaterial.MaterialStatus == null || (contentMaterialAction.Length > 0 && contentMaterialAction.Contains(contentMaterial.MaterialStatus)))
                            {
                                content.Properties = contentMaterial.Properties;
                                var newState = !string.IsNullOrEmpty(state) ? state : AssetOptions.DefaultMaterialStatus;
                                var updateContent = await _contentManager.UpdateMaterialStatusAsync(content, newState);
                                await RequestMaterialAssetActiveAsync(content.Id, newState);
                                return Json(new { Succeeded = updateContent.Succeeded, Data = "", Message = "" });
                            }
                            else
                            {
                                return Json(new { Succeeded = false, Data = "", Message = "Content has been assigned status" });
                            }
                        }
                        else if (cResult.Exception != null && cResult.Exception is UnauthorizedAccessException)
                        {
                            return Json(new { Succeeded = false, Data = "", Message = cResult.Message });
                        }
                        else
                        {
                            var message = cResult.Message ?? "";
                            var exception = cResult.Exception;
                            while (exception != null)
                            {
                                message += exception.Message + "\n";
                                exception = exception.InnerException;
                            }
                            return Json(new { Succeeded = false, Data = "", Message = message });
                        }
                    }
                }
                else
                {
                    return Json(OperationResult.Failed(null, "Not supported yet"));
                }
                return Json(new { Succeeded = false, Data = "", Message = cResult.Message });
            }
            catch (Exception ex)
            {
                return Json(new { Succeeded = false, Data = "", Message = ex.Message });
            }
        }

        public async Task<OperationResult> RequestMaterialAssetActiveAsync(Guid contentId, string state)
        {
            try
            {
                var assets = await _mediaAssetService.GetLstActivatedAssetAsync(contentId);
                foreach (var item in assets)
                {
                    var assetMaterial = new AssetMaterialModel(item);
                    if (string.IsNullOrEmpty(assetMaterial.MaterialStatus))
                    {
                        await _assetStore.UpdateMaterialStatusAsync(item, state);
                    }
                }
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpGet]
        [Permission("MaterialStatistical")]
        public async Task<IActionResult> GetContentForMaterialStatisticalAsync([DataSourceRequest] DataSourceRequest request
            , string filterText
            , ContentFilterProfile filterProfile
            , FilterModel filterModel
            , DateTimeOffset? startDate
            , DateTimeOffset? endDate
            , string userNames
            , string filterMaterialStatus
            , Guid? programmeId = null
            )
        {
            if (filterModel != null) filterModel.WholeWord = true;
            if (!startDate.HasValue) startDate = DateTimeOffset.Now.AddDays(-7);
            if (!endDate.HasValue) endDate = DateTimeOffset.Now;
            var userNameArr = string.IsNullOrEmpty(userNames) ? null : JsonConvert.DeserializeObject<string[]>(userNames);
            if (string.IsNullOrEmpty(filterModel.SearchText))
            {
                filterModel.SearchText = filterText;
            }
            var contents = (await _contentManager.GetQueryByFilterProfileAsync(filterProfile, filterModel, filterMaterialStatus))
                .Where(a => !programmeId.HasValue || a.ProgrammeId == programmeId)
                .Where(a => userNameArr == null || !userNameArr.Any() || (!string.IsNullOrEmpty(a.CreatedUser) && userNameArr.Contains(a.CreatedUser)))
                //.Where(a => !startDate.HasValue || a.CreatedDate >= startDate.Value)
                //.Where(a => !endDate.HasValue || a.CreatedDate <= endDate.Value)
                .Where(a => a.CreatedDate >= startDate.Value)
                .Where(a => a.CreatedDate <= endDate.Value)
                .OrderByDescending(a => a.CreatedDate)
                .Select(c => new ContentStatisticalMaterialViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    Description = c.Description,
                    ContentTypeId = c.ContentTypeId,
                    ContentTypeName = c.ContentType.Name ?? "",
                    ProgrammeName = c.Programme.Name ?? "",
                    ProgrammeId = c.ProgrammeId,
                    Archived = c.Archived,
                    Duration = c.Duration,
                    Status = c.Status,
                    Revision = c.Revision,
                    CreatedUser = c.CreatedUser,
                    ModifiedUser = c.ModifiedUser,
                    CreatedDate = c.CreatedDate,
                    BroadcastDate = c.BroadcastDate,
                    MaterialStatus = string.IsNullOrEmpty(new ContentMaterialModel(c).MaterialStatus) ? ""
                            : (new ContentMaterialModel(c).MaterialStatus.Equals("Cancelled")) ? "" : new ContentMaterialModel(c).MaterialStatus,
                    MaterialStatusLastModified = new ContentMaterialModel(c).MaterialStatusLastModified,
                    MaterialStatusModifiedUser = new ContentMaterialModel(c).MaterialStatusModifiedUser ?? "",
                    Properties = c.Properties
                }).ToList();
            ;
            if (_stateProvider != null)
            {
                var statsNumber = new Dictionary<string, int>();
                var materialStatusFilterOption = _assetOptionsSnapshot.Value.MaterialOptions?.MaterialStatusFilter;
                if (materialStatusFilterOption?.Any() ?? false)
                {
                    foreach (var item in materialStatusFilterOption)
                    {
                        var count = contents.Where(a => !string.IsNullOrEmpty(a.MaterialStatus) && a.MaterialStatus.Equals(item));
                        statsNumber.Add(item, count.Count());
                    }
                }
                return Json(new { Contents = contents.ToDataSourceResultAsync(request), StatsNumber = statsNumber });
            }
            return Json(new { Contents = contents.ToDataSourceResultAsync(request) });
        }

        [HttpGet]
        [Permission("MaterialStatistical")]
        public async Task<IActionResult> GetUsersForMaterialStatisticalAsync(
            [FromServices] UserManager userManager
            , [FromServices] ISecurityGroupStore<Groups, Users, Roles> groupStore
            , Guid? groupId
            , string filterUser
            , string[] userSelected
            , int skip = 0
            , int take = 20
            )
        {
            var users = Enumerable.Empty<Users>();
            if (groupId.HasValue)
            {
                var group = await groupStore.GetByIdAsync(groupId.Value);
                if (group != null)
                {
                    users = await groupStore.GetUsersAsync(group);
                }
                else
                {
                    return Json(OperationResult.Failed(null, "Group not found"));
                }
            }
            else
            {
                users = await userManager.QueryAsync(null, false);
            }
            users = users
                .Where(a => userSelected.Length <= 0 || !userSelected.Contains(a.UserName))
                .Where(a => string.IsNullOrEmpty(User.GetName()) || a.UserName != User.GetName())
                .Where(a => string.IsNullOrEmpty(filterUser) || a.UserName.Contains(filterUser))
                .Skip(skip)
                .Take(take)
                ;
            var showMore = false;
            var skipNextTime = skip + users.Count();
            if (users.Count() == take)
            {
                showMore = true;
            }
            var userResult = users.Select(a => new ContentUserInfoPart(a));
            return Json(new OperationResult { Data = new { Users = userResult, ShowMore = showMore, SkipNextTime = skipNextTime } }.OperationSucceeded());
        }
        [HttpGet]
        [Permission("MaterialStatistical")]
        public async Task<IActionResult> GetGroupsForMaterialStatisticalAsync([FromServices] GroupManager groupManager)
        {
            var groups = (await groupManager.QueryAsync()).ToList();
            foreach (var item in groups)
            {
                if (!(item.ParentId.HasValue && groups.Select(a => a.Id).Contains(item.ParentId.Value)))
                {
                    item.ParentId = null;
                }
            }
            return Json(groups);
        }

        [HttpGet]
        [Permission("MaterialStatistical")]
        public async Task<IActionResult> GetContentMaterialStatsAsync(
            int? lastDays
            , DateTimeOffset? startDate
            , DateTimeOffset? endDate
        )
        {
            var contents = (await _contentManager.QueryAsync())
                .Select(c => new ContentStatisticalMaterialViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    Description = c.Description,
                    ContentTypeId = c.ContentTypeId,
                    ContentTypeName = c.ContentType.Name ?? "",
                    ProgrammeName = c.Programme.Name ?? "",
                    ProgrammeId = c.ProgrammeId,
                    Archived = c.Archived,
                    Duration = c.Duration,
                    Status = c.Status,
                    Revision = c.Revision,
                    CreatedUser = c.CreatedUser,
                    ModifiedUser = c.ModifiedUser,
                    CreatedDate = c.CreatedDate,
                    BroadcastDate = c.BroadcastDate,
                    MaterialStatus = string.IsNullOrEmpty(new ContentMaterialModel(c).MaterialStatus) ? ""
                            : (new ContentMaterialModel(c).MaterialStatus.Equals("Cancelled")) ? "" : new ContentMaterialModel(c).MaterialStatus,
                    MaterialStatusLastModified = new ContentMaterialModel(c).MaterialStatusLastModified,
                    MaterialStatusModifiedUser = new ContentMaterialModel(c).MaterialStatusModifiedUser ?? "",
                    Properties = c.Properties
                })
                ;
            if (!endDate.HasValue) endDate = DateTimeOffset.Now;
            if (!startDate.HasValue && lastDays.HasValue)
            {
                startDate = endDate.Value.AddDays(-lastDays.Value);
            }
            contents = contents
                .Where(a => !a.MaterialStatusLastModified.HasValue
                    ||
                    (a.MaterialStatusLastModified.HasValue && a.MaterialStatusLastModified.Value < endDate && a.MaterialStatusLastModified > startDate))
                ;
            return Json("");
        }
    }
}
