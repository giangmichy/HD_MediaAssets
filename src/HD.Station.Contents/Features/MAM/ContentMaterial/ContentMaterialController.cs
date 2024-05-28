using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.AspNetCore.Mvc;
using HD.Station.Common.States;
using HD.Station.Contents.Features.MAM.Contents.Models;
using HD.Station.Contents.Models;
using HD.Station.Contents.Stores;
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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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
        private IEmployeeManager _employeeManager;
        private IContentStore _contentStore;
        private UserManager _userManager;
        public ContentMaterialController(
            ILogger<ContentController> logger,
            IOptions<ContentOptions> options,
            IServiceProvider serviceProvider,
            INotificationService notificationService,
            IOptionsSnapshot<AssetOptions> assetOptionsSnapshot,
            IProgrammeManager programmeStore,
            IContentsManager contentService,
            IMediaAssetService mediaAssetService,
            IAssetStore assetStore,
            IEmployeeManager employeeManager,
            IContentStore contentStore,
            UserManager userManager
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
            _employeeManager = employeeManager;
            _contentStore = contentStore;
            _userManager = userManager;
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
        public async Task<IActionResult> MaterialStatisticalAsync([FromServices] ISecurityGroupStore<Groups, Users, Roles> groupStore,string layout, Guid? programmeId = null, Guid? userId = null)
        {
            if (_stateProvider == null) return NotFound();
            ViewBag.Layout = layout;
            var cate = nameof(AssetMaterialModel.MaterialStatus);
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
            if (!string.IsNullOrEmpty(User.GetEmployeeId()))
            {
                var getEmployee = await _employeeManager.ReadByIdAsync(Guid.Parse(User.GetEmployeeId()));
                if(getEmployee.ViewItem != null)
                {
                    if (getEmployee.ViewItem.OrgUnitId.HasValue) {

                        ViewBag.DepartmentId = getEmployee.ViewItem.OrgUnitId.Value;
                        var department = await groupStore.GetByIdAsync(getEmployee.ViewItem.OrgUnitId.Value);
                        ViewBag.DepartmentName = department?.Name;
                    }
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
            , FilterModel filterModel
            , DateTimeOffset? startDate
            , DateTimeOffset? endDate
            , string filterMaterialStatus
            , Guid? departmentId,
            Guid? employeeId
            , Guid? programmeId = null
            )
        {
            var date = DateTimeOffset.Now;
            var firstDayOfMonth = (new DateTime(date.Year, date.Month, 1));
            var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);
            if (filterModel != null) filterModel.WholeWord = true;
            if (!startDate.HasValue) startDate = firstDayOfMonth;
            if (!endDate.HasValue) endDate = lastDayOfMonth;
            if (string.IsNullOrEmpty(filterModel.SearchText))
            {
                filterModel.SearchText = filterText;
            }
            var users = new List<string>();
            if (employeeId.HasValue)
            {
                users = (await _userManager.QueryAsync()).Where(a => a.EmployeeId.HasValue).Where(a => a.EmployeeId.Value == employeeId.Value).Select(a => a.UserName).ToList();
            }
            //else if (departmentId.HasValue)
            //{
            //    var employees = (await _employeeManager.QueryAsync()).Where(a => a.OrgUnitId.HasValue).Where(a => a.OrgUnitId == departmentId).Select(a => a.Id).ToList();
            //    users = (await _userManager.QueryAsync()).Where(a => a.EmployeeId.HasValue).Where(a => employees != null && employees.Contains(a.EmployeeId.Value)).Select(a => a.UserName).ToList();
            //}
            
           var  query = await _contentStore.FilterMaterialStatusAsync(startDate, endDate, filterMaterialStatus, departmentId, users);

            query = query.Where(a => !programmeId.HasValue || a.ProgrammeId == programmeId)
               .Where(a => string.IsNullOrEmpty(filterText) || a.Name.Contains(filterText) || a.Code.Contains(filterText) || a.CreatedUser.Contains(filterText));
            //var te = query.Count();
            var contents = query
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
                    MaterialUser = new ContentMaterialModel(c).MaterialUser_SceneReview ?? "",
                    MaterialDate = new ContentMaterialModel(c).MaterialDate_SceneReview,
                    Properties = c.Properties
                })
                .ToList().OrderByDescending(a => a.MaterialDate).ToList();
            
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
        [HttpPost]
        [Permission("MaterialStatistical")]
        public async Task<IEnumerable<DropdownlistContentOption>> GetEmployeesDropdownListPostForMaterialAsync(Guid? departmentId)
        {
            var employees = (await _employeeManager.QueryAsync())
                .Where(a => a.OrgUnitId.HasValue)
                .Where(a => !departmentId.HasValue || a.OrgUnitId == departmentId)
                .Include(e => e.OrgUnit)
            .Select(m => new DropdownlistContentOption() { Id = m.Id, Name = m.FullName, Group = m.OrgUnit == null ? "Other" : string.IsNullOrEmpty(m.OrgUnit.Name) ? "Other" : m.OrgUnit.Name }).OrderBy(item => item.Name)
            .ToList();
            return employees;

        }
       
        [HttpGet]
        [Permission("MaterialStatistical")]
        public async Task<IEnumerable<DropdownlistContentOption>> GetDepartmentDropdownListForMaterialAsync([FromServices] ISecurityGroupStore<Groups, Users, Roles> groupStore)
        {
            var departmentLevel = OULevel.Department.IntValue();
            var departments = await groupStore.Query()
                .Where(g => !g.Disabled && g.OULevel == departmentLevel)
                .OrderBy(g => g.Name)
              .Select(g => new DropdownlistContentOption { Id = g.Id, Name = g.Name })
              .ToListAsync();
            return departments;
        }
        [HttpGet]
        [Permission("MaterialStatistical")]
        public async Task<IEnumerable<DropdownlistContentOption>> GetProgrammeDropdownListForMaterialAsync()
        {
            var employees = (await _programmeManager.QueryAsync())
                .Where(a => !a.Disabled)
            .Select(m => new DropdownlistContentOption() { Id = m.Id, Name = m.Name }).OrderBy(item => item.Name)
            .ToList();
            return employees;

        }
    }
}
