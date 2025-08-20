using System.Globalization;
using System.Net.WebSockets;
using System.Text.RegularExpressions;
using HD.Station.Common.States;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Contents.Features.MAM.Contents.Models;
using HD.Station.Contents.Features.MAM.Shared;
using HD.Station.Contents.Manager;
using HD.Station.Contents.Models;
using HD.Station.Contents.SqlServer;
using HD.Station.Contents.Stores;
using HD.Station.HumanResource;
using HD.Station.Jobs;
using HD.Station.Kendo.Queryable.Extensions;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Models;
using HD.Station.Metadata.V2;
using HD.Station.Notification;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Station.Upload.Abstractions;
using HD.Workflow;
using HD.Workflow.Core;
using HD.Workflow.Data;
using HD.Workflow.Models;
using Juice.Measurement;
using Kendo.Mvc;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.Infrastructure.Implementation;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HD.Station.Contents.Features.MAM.Contents
{
    [Area("MAM")]
    public class ContentController : MAMController
    {
        private IContentProvider _contentProvider;
        private readonly IWorkflowService _workflowService;
        private ISecurityGroupStore<Groups, Users, Roles> _groupStore;

        private readonly IAssetStore _assetStore;
        private readonly IContentActiveAssetStore _activeAssetStore;
        private readonly IContentEpisodeManager _contentEpisodeManager;
        private readonly IContentsManager _contentManager;
        private readonly IContentSubjectStore _contentSubjectStore;
        private readonly ICurrentUserAccessor _currentUserAccessor;
        private readonly ILogger _logger;
        private readonly IMediaAssetService _mediaAssetService;
        private IOptionsSnapshot<ContentOptions> _contentOptionsSnapshot;
        private ContentOptions Options => _contentOptionsSnapshot.Value;
        private readonly IProgrammeManager _programmeManager;
        private readonly IProgrammeGroupManager _programmeGroupManager;
        private readonly IResourceAuthorizationService _resourceAuthorization;
        private readonly ISceneCommentStore _sceneCommentStore;
        private readonly ISceneStore _sceneStore;
        private readonly IStringLocalizer _localizer;
        private readonly ISubjectManager _subjectManager;
        private readonly IUploadTypeProvider _uploadTypeProvider;
        private readonly IWorkflowStore _workflowStore;
        private readonly JobManager _jobManager;
        private readonly JobTemplateManager _templateManager;
        private readonly SceneManager _sceneManager;

        private readonly ISceneCaptionStore _sceneCaptionStore;
        //OTT & ContentEpisode
        private readonly IOTTManager _oTTManager;

        private INotificationService _notificationService;

        private readonly IStateProvider _stateProvider;
        private readonly Station.Metadata.IDataFieldModelManager _dataFieldManager;
        private readonly IOptionsSnapshot<AssetOptions> _assetOptionsSnapshot;
        private AssetOptions AssetOptions => _assetOptionsSnapshot.Value;

        public const string FILTER_METADATA = "MAM.Filter";
        public const string CONTENT_METADATA = "MAM.Content";
        public const string EXTENDED_METADATA = "MAM.Metadata";


        public ContentController(
            IWorkflowService workflowService,
            ISecurityGroupStore<Groups, Users, Roles> groupStore,
            IAssetStore assetStore,
            IContentActiveAssetStore activeAssetStore,
            IContentEpisodeManager contentEpisodeManager,
            IContentsManager contentService,
            IContentSubjectStore contentSubjectStore,
            ICurrentUserAccessor currentUserAccessor,
            ILogger<ContentController> logger,
            IMediaAssetService mediaAssetService,
            IOTTManager oTTManager,
            IProgrammeManager programmeStore,
            IProgrammeGroupManager programmeGroupManager,
            ISceneCommentStore sceneCommentStore,
            ISceneStore sceneStore,
            IServiceProvider serviceProvider,
            IStringLocalizer<ContentController> localizer,
            ISubjectManager subjectManager,
            IUploadTypeProvider uploadTypeProvider,
            IWorkflowStore workflowStore,
            SceneManager sceneManager,
            ISceneCaptionStore sceneCaptionStore,
            Station.Metadata.IDataFieldModelManager dataFieldManager,
            INotificationService notificationService,
            IOptionsSnapshot<AssetOptions> assetOptionsSnapshot,
            IOptionsSnapshot<ContentOptions> contentOptionsSnapshot
            )
        {
            _contentProvider = serviceProvider.GetService<IContentProvider>();
            _workflowService = workflowService;
            _groupStore = groupStore;
            _activeAssetStore = activeAssetStore;
            _assetStore = assetStore;
            _contentEpisodeManager = contentEpisodeManager;
            _contentManager = contentService;
            _contentSubjectStore = contentSubjectStore;
            _currentUserAccessor = currentUserAccessor;
            _jobManager = serviceProvider.GetService<JobManager>();
            _localizer = localizer;
            _logger = logger;
            _mediaAssetService = mediaAssetService;
            _contentOptionsSnapshot = contentOptionsSnapshot;
            _oTTManager = oTTManager;
            _programmeManager = programmeStore;
            _programmeGroupManager = programmeGroupManager;
            _resourceAuthorization = serviceProvider.GetService<IResourceAuthorizationService>();
            _sceneCommentStore = sceneCommentStore;
            _sceneManager = sceneManager;
            _sceneStore = sceneStore;
            _subjectManager = subjectManager;
            _templateManager = serviceProvider.GetService<JobTemplateManager>();
            _uploadTypeProvider = uploadTypeProvider;
            _workflowStore = workflowStore;
            _sceneCaptionStore = sceneCaptionStore;
            _dataFieldManager = dataFieldManager;
            _stateProvider = serviceProvider.GetService<IStateProvider<AssetMaterialModel>>();
            _notificationService = notificationService;
            _assetOptionsSnapshot = assetOptionsSnapshot;
        }
        #region Load Content Selector        
        [HttpGet]
        [AllowAnonymous]
        //[Permission(nameof(Index))]
        public async Task<IActionResult> AddNewsAsync(Guid id, ContentSelectorFilter filter, [FromServices] IContentStore contentStore,
             long duration, string name, Guid rundownId)
        {
            var request = new DataSourceRequest()
            {
                Page = filter.Page,
                PageSize = filter.PageSize,
            };
            var start = DateTimeOffset.Now;
            var last = DateTimeOffset.Now;
            var vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            var today = new DateTimeOffset(TimeZoneInfo.ConvertTime(DateTimeOffset.Now.Date, vnTimeZone));
            var departments = (await _groupStore.Query().Include(a => a.Parent)
                .AuthorizeAsync(_resourceAuthorization, new ContentOperationAuthorizationRequirement() { Name = "listcontent" }))
                .Where(g => !g.Disabled)
                .Where(g => g.OULevel == OULevel.Department.IntValue())
                .OrderBy(g => g.Name)
                .Select(g => new DropdownlistContentOption { Id = g.Id, Name = g.Name, Group = g.Parent != null ? g.Parent.Name : _localizer["Orther"].Value, GroupId = g.ParentId })
                .ToList();
            //Logger.LogInformation($"[AddNews] Get departments taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var dids = departments
                .Where(a => !filter.DepartmentGroupId.HasValue || filter.DepartmentGroupId == a.GroupId)
                .Select(d => d.Id);

            var programmes = (await _programmeManager
                .GetAuthorizedProgrammesAsync(new ContentOperationAuthorizationRequirement { Name = "RundownAddNews" }))
                .Where(p => !p.Disabled)
                .OrderBy(p => p.Name)
                .Select(e => new DropdownlistContentOption { Id = e.Id, Name = e.Name })
                .ToList();
            //Logger.LogInformation($"[AddNews] Get programmes taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var pids = programmes.Select(p => p.Id);

            List<Content> checkedResult = new List<Content>();

            if (filter.CheckedContentIds != null)
            {
                checkedResult = contentStore.Query()
                   .Include(c => c.Group)
                   .Where(c => filter.CheckedContentIds.Contains(c.Id))
                   .ToList();

                if (checkedResult.Count > 0)
                {
                    checkedResult = checkedResult.OrderBy(c => filter.CheckedContentIds.IndexOf(c.Id)).ToList();
                }
            }

            var states = new List<ApprovalStatus>();
            states.Add(ApprovalStatus.Accepted);

            //var broadcasteds = segmentStore.Query()
            //    .Include(s => s.Block).ThenInclude(b => b.Rundown)
            //    .Where(s => s.ContentId.HasValue)
            //    .Where(s => s.Block.Rundown.StartDate >= today && !s.Block.Rundown.RunLogsCollected)
            //    .OrderByDescending(s => s.Block.Rundown.StartDate)
            //    .Select(s => s.ContentId.Value).ToList();
            var broadcastedContents = (await _contentManager.QueryAsync())
                .Where(c => c.LastRun != null).Select(c => c.Id).ToList();

            //Logger.LogInformation($"[AddNews] Get broadcasteds taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var queries = contentStore.Query().Where(c => !c.ContentTypeId.HasValue);

            var acceptNodeActivityIds = Options.ProductionAcceptActivityIds?.ToList();
            if (acceptNodeActivityIds == null || !acceptNodeActivityIds.Any())
            {
                acceptNodeActivityIds = new List<Guid>();
                acceptNodeActivityIds.Add(Guid.Parse("7d17f5ab-7843-e811-846d-00155d0a2e00"));
            }
            if (acceptNodeActivityIds != null)
            {
                queries = contentStore.FilterByApproval(contentStore.Query().Where(c => !c.ContentTypeId.HasValue), acceptNodeActivityIds, states);
            }

            queries = queries.Include(c => c.Group)
                .Include(c => c.ContentSubjects).ThenInclude(cs => cs.Subject)
                .Where(c => c.Status != MediaStatus.Removed)
                .Where(c => !c.OUId.HasValue || dids.Contains(c.OUId.Value))
                .Where(c => pids.Contains(c.ProgrammeId))
                .Where(c => filter.KeyWord == null || c.Name.Contains(filter.KeyWord.Trim()) || c.CreatedUser == filter.KeyWord.Trim() || c.Code == filter.KeyWord.Trim())
                .Where(c => filter.UserName == null || c.CreatedUser == filter.UserName)
                .Where(c => filter.CheckedContentIds == null || !filter.CheckedContentIds.Contains(c.Id))
                .Where(c => filter.DepartmentId == null || c.OUId == filter.DepartmentId)
                .Where(c => !filter.SubjectId.HasValue || c.ContentSubjects.Any(cs => cs.SubjectId == filter.SubjectId))
                .Where(c => !filter.ProgrammeId.HasValue || c.ProgrammeId == filter.ProgrammeId);

            if (filter.CreateDate.HasValue)
            {
                queries = queries.Where(c => c.BroadcastDate.HasValue && c.BroadcastDate.Value.Date == filter.CreateDate.Value.Date);
            }

            switch (filter.Broadcasted)
            {
                case "broadcasted":
                    queries = queries.Where(c => c.RunCount > 0 || broadcastedContents.Contains(c.Id));
                    break;
                case "un-broadcasted":
                    queries = queries.Where(c => c.RunCount == 0).Where(c => !broadcastedContents.Contains(c.Id));
                    break;
            }

            var contentIds = queries.OrderByDescending(c => c.CreatedDate).Select(a => a.Id);

            var resultCount = contentIds.Count();

            var ids = contentIds.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToArray();
            var departmentGroup = filter.DepartmentGroupId.HasValue ? (await _groupStore.GetByIdAsync(filter.DepartmentGroupId.Value)) : null;
            //var result = queries.ToDataSourceResult(request);
            var result = new DataSourceResult
            {
                Total = resultCount
            };
            //Logger.LogInformation($"[AddNews] Get contents taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            //var data = (ICollection<Contents.Data.Content>)result.Data;
            var dc = ids.Count();
            //var ids = data.Select(c1 => c1.Id).ToArray();
            result.Data = contentStore.Query().Include(a => a.Group).Where(c => ids.Contains(c.Id)).OrderByDescending(c => c.CreatedDate).AsEnumerable();

            var playIds = ids.Concat(checkedResult.Select(c => c.Id).ToList()).Distinct().ToList();

            var playeds = await contentStore.GetRudownPlayedCountAsync(playIds);

            //Logger.LogInformation($"[AddNews] Get playeds taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var subjects = _subjectManager.GetAllAsync().Result.Where(e => !e.Disabled).Select(e => new DropdownlistContentOption { Id = e.Id, Name = e.Name })
                .OrderBy(a => a.Name)
                .ToList();
            //_contentLogger.LogInformation($"[AddNews] Get subjects taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;

            var model = new NewsSelectorModel()
            {
                PlayedTime = playeds,
                RundownId = rundownId,
                BlockDuration = duration,
                BlockName = name,
                Result = result,
                Filter = filter,
                Programmes = programmes,
                CheckedContents = checkedResult,
                Departments = departments,
                Subjects = subjects,
                DepartmentGroup = departmentGroup
            };


            if (dc >= request.PageSize)
            {
                model.Skip = request.Page * dc;
                model.Order = model.Skip - dc + 1;
            }
            else
            {
                model.Skip = result.Total;
                model.Order = model.Skip - dc + 1;
            }
            //Logger.LogInformation($"[AddNews] Total taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start)}");
            return View(model);
        }
        [HttpPost]
        [AllowAnonymous]
        //[Permission(nameof(Index))]
        public async Task<IActionResult> AddNewsAsync(Guid id, NewsSelectorModel model)
        {
            return RedirectToAction("AddContentNews", "Rundowns", new { id, ContentIds = model.ContentIds, area = "Production" });
        }
        [HttpGet]
        [AllowAnonymous]
        //[Permission(nameof(Index))]
        public async Task<IActionResult> ImportNewsAsync(Guid id, ContentSelectorFilter filter, [FromServices] IContentStore contentStore,
             long duration, string name, Guid rundownId)
        {
            var request = new DataSourceRequest()
            {
                Page = filter.Page,
                PageSize = filter.PageSize,
            };

            var vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            var today = TimeZoneInfo.ConvertTime(DateTimeOffset.Now, vnTimeZone);

            var departments = _groupStore.Query()
                .AuthorizeAsync(_resourceAuthorization, new ContentOperationAuthorizationRequirement() { Name = "listcontent" }).Result
                .Where(g => !g.Disabled)
                .Where(g => g.OULevel == 2)
                .OrderBy(g => g.Name)
                .Select(g => new DropdownlistContentOption { Id = g.Id, Name = g.Name })
                .ToList();

            var dids = departments.Select(d => d.Id);

            var programmes = _programmeManager
                 .GetAuthorizedProgrammesAsync(new ContentOperationAuthorizationRequirement { Name = "RundownAddNews" })
                 .Result
                 .Where(p => !p.Disabled)
                 .OrderBy(p => p.Name)
                 .Select(e => new DropdownlistContentOption { Id = e.Id, Name = e.Name })
                 .ToList();

            var pids = programmes.Select(p => p.Id);

            List<Content> checkedResult = new List<Content>();

            if (filter.CheckedContentIds != null)
            {
                checkedResult = contentStore.Query()
                   .Include(c => c.Group)
                   .Where(c => filter.CheckedContentIds.Contains(c.Id))
                   .ToList();

                if (checkedResult.Count > 0)
                {
                    checkedResult = checkedResult.OrderBy(c => filter.CheckedContentIds.IndexOf(c.Id)).ToList();
                }
            }

            var states = new List<ApprovalStatus>();
            states.Add(ApprovalStatus.Accepted);

            var broadcastedContents = (await _contentManager.QueryAsync())
                .Where(c => c.LastRun != null).Select(c => c.Id).ToList();

            var queries = contentStore.Query().Where(c => !c.ContentTypeId.HasValue);
            var count = queries.Count();
            var acceptNodeActivityIds = Options.ProductionAcceptActivityIds?.ToList();
            if (acceptNodeActivityIds == null || !acceptNodeActivityIds.Any())
            {
                acceptNodeActivityIds = new List<Guid>();
                acceptNodeActivityIds.Add(Guid.Parse("7d17f5ab-7843-e811-846d-00155d0a2e00"));
            }
            if (acceptNodeActivityIds != null)
            {
                queries = contentStore.FilterByApproval(contentStore.Query().Where(c => !c.ContentTypeId.HasValue), acceptNodeActivityIds, states);
            }

            queries = queries.Include(c => c.Group)
               .Include(c => c.ContentSubjects).ThenInclude(cs => cs.Subject)
               .Where(c => c.Status != MediaStatus.Removed)
               .Where(c => !c.OUId.HasValue || dids.Contains(c.OUId.Value))
               .Where(c => pids.Contains(c.ProgrammeId))
               .Where(c => filter.KeyWord == null || c.Name.Contains(filter.KeyWord.Trim()) || c.CreatedUser == filter.KeyWord.Trim() || c.Code == filter.KeyWord.Trim())
               .Where(c => filter.UserName == null || c.CreatedUser == filter.UserName)
               .Where(c => filter.CheckedContentIds == null || !filter.CheckedContentIds.Contains(c.Id))
               .Where(c => filter.DepartmentId == null || c.OUId == filter.DepartmentId)
               .Where(c => !filter.SubjectId.HasValue || c.ContentSubjects.Any(cs => cs.SubjectId == filter.SubjectId))
               .Where(c => !filter.ProgrammeId.HasValue || c.ProgrammeId == filter.ProgrammeId);
            var count2 = queries.Count();
            if (filter.CreateDate.HasValue)
            {
                queries = queries.Where(c => c.BroadcastDate == filter.CreateDate.Value.Date);
            }

            switch (filter.Broadcasted)
            {
                case "broadcasted":
                    queries = queries.Where(c => c.RunCount > 0 || broadcastedContents.Contains(c.Id));
                    break;
                case "un-broadcasted":
                    queries = queries.Where(c => c.RunCount == 0).Where(c => !broadcastedContents.Contains(c.Id));
                    break;
            }

            queries = queries.OrderByDescending(c => c.CreatedDate);

            var result = queries.ToDataSourceResult(request);
            var data = (ICollection<Content>)result.Data;
            var dc = data.Count();

            //get played today content
            //var playeds = SegmentStore.Query()
            //	.Include(s => s.Block).ThenInclude(b => b.Rundown)
            //	.Where(s => s.ContentId.HasValue)
            //	.Where(s => s.Block.Rundown.StartDate.Date >= today.Date && !s.Block.Rundown.RunLogsCollected)
            //	//.Where(s => !s.Block.Rundown.RunLogsCollected)
            //	.Where(s => data.Select(c => c.Id).Contains(s.ContentId.Value) || checkedResult.Select(c => c.Id).Contains(s.ContentId.Value))
            //	.GroupBy(s => s.ContentId.Value)
            //	.ToDictionary(gr => gr.Key, gr => gr.Count());
            var playIds = data.Select(c => c.Id).Concat(checkedResult.Select(c => c.Id).ToList()).Distinct().ToList();
            var playeds = await contentStore.GetRudownPlayedCountAsync(playIds);
            var subjects = _subjectManager.GetAllAsync().Result.Where(e => !e.Disabled).Select(e => new DropdownlistContentOption { Id = e.Id, Name = e.Name }).ToList();

            var model = new NewsSelectorModel()
            {
                PlayedTime = playeds,
                RundownId = rundownId,
                BlockDuration = duration,
                BlockName = name,
                Result = result,
                Filter = filter,
                Programmes = programmes,
                CheckedContents = checkedResult,
                Departments = departments,
                Subjects = subjects
            };

            if (dc >= request.PageSize)
            {
                model.Skip = request.Page * dc;
                model.Order = model.Skip - dc + 1;
            }
            else
            {
                model.Skip = result.Total;
                model.Order = model.Skip - dc + 1;
            }

            return View(model);
        }
        [HttpPost]
        [AllowAnonymous]
        //[Permission(nameof(Index))]
        public async Task<IActionResult> ImportNewsAsync(Guid id, NewsSelectorModel model)
        {
            return RedirectToAction("ImportContentNews", "Rundowns", new { id, ContentIds = model.ContentIds, area = "Production" });
        }
        [HttpGet]
        //[Permission(nameof(Index))]
        public async Task<IActionResult> ImportRundownsAsync(Guid id, ContentSelectorFilter filter, [FromServices] IContentStore contentStore,
             long duration, string name, Guid rundownId)
        {
            var request = new DataSourceRequest()
            {
                Page = filter.Page,
                PageSize = filter.PageSize,
            };
            var start = DateTimeOffset.Now;
            var last = DateTimeOffset.Now;
            var vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            var today = new DateTimeOffset(TimeZoneInfo.ConvertTime(DateTimeOffset.Now.Date, vnTimeZone));

            //var rundown = await Manager.GetByIdAsync(id);

            if (rundownId == null)
            {
                return NotFound();
            }

            var departments = (await _groupStore.Query().Include(a => a.Parent)
                .AuthorizeAsync(_resourceAuthorization, new ContentOperationAuthorizationRequirement() { Name = "listcontent" }))
                .Where(g => !g.Disabled)
                .Where(g => g.OULevel == OULevel.Department.IntValue())
                .OrderBy(g => g.Name)
                .Select(g => new DropdownlistContentOption { Id = g.Id, Name = g.Name, Group = g.Parent != null ? g.Parent.Name : _localizer["Orther"].Value, GroupId = g.ParentId })
                .ToList();
            //Logger.LogInformation($"[AddNews] Get departments taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var dids = departments

                .Where(a => !filter.DepartmentGroupId.HasValue || filter.DepartmentGroupId == a.GroupId)
                .Select(d => d.Id);


            var contentCur = await contentStore.Query().Where(a => a.Id == id).FirstOrDefaultAsync();
            if (contentCur != null)
            {
                filter.ProgrammeId = contentCur.ProgrammeId;
            }

            List<Content> checkedResult = new List<Content>();


            //Logger.LogInformation($"[AddNews] Get broadcasteds taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var queries = contentStore.Query().Where(c => !c.ContentTypeId.HasValue).Where(a => a.Id != id);
            var count = queries.Count();


            queries = queries.Include(c => c.Group)
                .Include(c => c.ContentSubjects).ThenInclude(cs => cs.Subject)
                .Where(c => c.Status != MediaStatus.Removed)
                .Where(c => !c.OUId.HasValue || dids.Contains(c.OUId.Value))
                .Where(c => filter.KeyWord == null || c.Name.Contains(filter.KeyWord.Trim()) || c.CreatedUser == filter.KeyWord.Trim() || c.Code == filter.KeyWord.Trim())
                .Where(c => filter.UserName == null || c.CreatedUser == filter.UserName)
                .Where(c => filter.CheckedContentIds == null || !filter.CheckedContentIds.Contains(c.Id))
                .Where(c => filter.DepartmentId == null || c.OUId == filter.DepartmentId)
                .Where(c => !filter.SubjectId.HasValue || c.ContentSubjects.Any(cs => cs.SubjectId == filter.SubjectId))
            .Where(c => !filter.ProgrammeId.HasValue || c.ProgrammeId == filter.ProgrammeId);
            var count2 = queries.Count();
            if (filter.CreateDate.HasValue)
            {
                queries = queries.Where(c => c.BroadcastDate.HasValue && c.BroadcastDate.Value.Date == filter.CreateDate.Value.Date);
            }

            switch (filter.Broadcasted)
            {
                case "broadcasted":
                    queries = queries.Where(c => c.RunCount > 0);
                    break;
                case "un-broadcasted":
                    queries = queries.Where(c => c.RunCount == 0);
                    break;
            }

            var contentIds = queries.OrderByDescending(c => c.CreatedDate).Select(a => a.Id);


            var resultCount = contentIds.Count();

            var ids = contentIds.Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToArray();
            var departmentGroup = filter.DepartmentGroupId.HasValue ? (await _groupStore.GetByIdAsync(filter.DepartmentGroupId.Value)) : null;
            var result = new DataSourceResult
            {
                Total = resultCount
            };
            //Logger.LogInformation($"[AddNews] Get contents taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var dc = ids.Count();
            result.Data = contentStore.Query().Include(a => a.Group).Where(c => ids.Contains(c.Id)).OrderByDescending(c => c.CreatedDate).AsEnumerable();

            //Logger.LogInformation($"[AddNews] Get playeds taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var subjects = _subjectManager.GetAllAsync().Result.Where(e => !e.Disabled).Select(e => new DropdownlistContentOption { Id = e.Id, Name = e.Name })
                .OrderBy(a => a.Name)
                .ToList();
            //Logger.LogInformation($"[AddNews] Get subjects taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;

            var model = new NewsSelectorModel()
            {
                RundownId = rundownId,
                Result = result,
                Filter = filter,
                CheckedContents = checkedResult,
                Departments = departments,
                Subjects = subjects,
                DepartmentGroup = departmentGroup,
                RundownName = name,
            };


            if (dc >= request.PageSize)
            {
                model.Skip = request.Page * dc;
                model.Order = model.Skip - dc + 1;
            }
            else
            {
                model.Skip = result.Total;
                model.Order = model.Skip - dc + 1;
            }
            //Logger.LogInformation($"[AddNews] Total taken {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start)}");
            return View(model);
        }
        public async Task<IActionResult> ImportRundownsAsync(Guid id, NewsSelectorModel model)
        {
            return RedirectToAction("ImportContentRundowns", "Rundowns", new { id, ContentIds = model.ContentIds, area = "Production" });
        }
        #endregion

        #region Export Content
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExportNewsAsync(DateTimeOffset? date)
        {
            var vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
            var today = TimeZoneInfo.ConvertTime(DateTimeOffset.Now, vnTimeZone);
            if (!date.HasValue)
            {
                date = today;
            }

            var planIds = _contentOptionsSnapshot.Value.ProgrammeOptions.ProgrammePlanId?.ToList() ?? new List<Guid>();

            List<Guid> programmeIdsOfPlan = null;

            if (planIds.Count() > 0)
            {
                programmeIdsOfPlan = (await _programmeManager.QueryAsync())
                   .Where(a => a.ProgrammeGroupId.HasValue && planIds.Contains(a.ProgrammeGroupId.Value))
                   .Select(jp => jp.Id)
                   .Distinct()
                   .ToList();
            }

            var contents = (await _contentManager.QueryAsync())
                .Where(c => !c.ContentTypeId.HasValue)
                .Where(c => c.Status != MediaStatus.Removed)
                .Where(c => programmeIdsOfPlan == null || programmeIdsOfPlan.Contains(c.ProgrammeId))
                .Where(c => c.BroadcastDate.HasValue)
                .Where(c => c.BroadcastDate.Value.Date == date.Value.Date)
                .Select(c => new { c.Id, c.Name, c.BroadcastDate })
                .ToList();

            return Json(contents);
        }

        //Vnews studio api
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> SearchRundownAsync(string keyword, DateTimeOffset? date, List<Guid> programmeIds)
        {
            //string strain = "Thời sự";
            //bool check = strain.Contains("thoi su");
            var contents = (await _contentManager.QueryAsync())
                .Where(c => !c.ContentTypeId.HasValue)
                .Where(c => c.Status != MediaStatus.Removed)
                .Where(c => c.Status != MediaStatus.Purged)
                .Where(c => programmeIds.Count <= 0 || programmeIds.Contains(c.ProgrammeId))
                .Where(c => string.IsNullOrEmpty(keyword) || c.Name.Contains(keyword))
                .Where(c => !date.HasValue || c.BroadcastDate >= date.Value.Date)
                .Where(c => !date.HasValue || c.BroadcastDate < date.Value.AddDays(1).Date)
                .OrderByDescending(c => c.CreatedDate)
                .Select(c => new
                {
                    Id = c.Id,
                    Name = c.Name,
                    Code = c.Code,
                    Programmeid = c.ProgrammeId,
                    Author = c.CreatedUser,
                    CreateDate = c.CreatedDate,
                    BroadcastDate = c.BroadcastDate
                }).Take(100).ToList();

            return Json(contents);
        }
        //[HttpGet]
        //public async Task<IActionResult> ExportSearchAsync(string userName, bool html, Guid? hot)
        //{
        //    var vnTimeZone = TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
        //    var today = TimeZoneInfo.ConvertTime(DateTimeOffset.Now, vnTimeZone);
        //    var today1 = today.Date.AddHours(10);
        //    //var hot = _rundownsSetting.Value.HotNewsId;

        //    List<Guid> programmeIdsOfPlan = null;

        //    //if (filter.PlanId.HasValue)
        //    //{
        //    //    programmeIdsOfPlan = _jobPriceStore.Query()
        //    //        .Where(jp => jp.PlanId == filter.PlanId.Value)
        //    //        .Where(jp => jp.ProgrammeId.HasValue)
        //    //        .Select(jp => jp.ProgrammeId.Value)
        //    //        .Distinct()
        //    //        .ToList();
        //    //}

        //    var newsProgrammes = _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.List).Result
        //       .Where(p => !p.Disabled)
        //       .Where(p => programmeIdsOfPlan == null || programmeIdsOfPlan.Contains(p.Id))
        //       .OrderBy(p => p.Name).Select(e => new DropdownlistContentOption { Id = e.Id, Name = e.Name }).ToList();

        //    var pids = newsProgrammes.Select(p => p.Id).ToList();

        //    var departments = _groupStore.Query()
        //        .AuthorizeAsync(_resourceAuthorization, new OperationAuthorizationRequirement() { Name = "listcontent" }).Result
        //        .Where(g => !g.Disabled)
        //        .Where(g => g.OULevel == OULevel.Department.IntValue())
        //        .OrderBy(g => g.Name)
        //        .Select(g => new DropdownlistContentOption { Id = g.Id, Name = g.Name })
        //        .ToList();

        //    var dids = departments.Select(d => d.Id);

        //    var expectedActivities = _contentOptionsSnapshot.Value.ExpectedActivities;

        //    var states = new List<ApprovalStatus>();
        //    states.Add(ApprovalStatus.Accepted);

        //    var queries = ContentStore.FilterByApproval(await _contentManager.QueryAsync(), expectedActivities, states)
        //        .Include(c => c.Group)
        //        .Include(c => c.Programme)
        //        .Where(c => !c.ContentTypeId.HasValue)
        //        .Where(c => pids.Contains(c.ProgrammeId))
        //        .Where(c => c.Status != MediaAssets.MediaStatus.Removed)
        //        .Where(c => userName == null || c.CreatedUser == userName)
        //        .Where(c => !c.OUId.HasValue || dids.Contains(c.OUId.Value))
        //        .Where(c => c.CreatedDate.Subtract(today.Date).TotalHours >= -9 && c.CreatedDate.Subtract(today.Date).TotalHours <= 10);
        //    //.Where(c => c.CreatedDate >= today.Date.AddHours(-9) && c.CreatedDate <= today.Date.AddHours(10));

        //    var todaySubtrack = today.Subtract(DateTimeOffset.MinValue).TotalDays;

        //    var result1 = queries.OrderByDescending(c => c.CreatedDate)
        //        .OrderBy(c => c.ProgrammeId == hot ? c.CreatedDate.Subtract(DateTimeOffset.MinValue.DateTime).TotalDays : c.BroadcastDate.HasValue ? c.BroadcastDate.Value.Subtract(today).TotalDays >= 0 ? todaySubtrack + c.BroadcastDate.Value.Subtract(today).TotalDays : int.MaxValue - Math.Abs(c.BroadcastDate.Value.Subtract(today).TotalDays) : int.MaxValue - Math.Abs(c.CreatedDate.Subtract(today).TotalDays))
        //        .ToList();

        //    var model = new ExportFilterViewModel()
        //    {
        //        Contents = result1
        //    };

        //    ViewResult view = View(model);
        //    if (html)
        //    {
        //        return view;
        //    }
        //    //return view;
        //    //var htmlStr = view.ToHtml(HttpContext);
        //    var htmlStr = await _razorViewToStringRenderer.RenderViewToStringAsync<ExportFilterViewModel>("~/Features/Production/Rundowns/Views/ExportSearch.cshtml", model);

        //    var replaces = _rundownsSetting.Value.ExportReplaces;

        //    return File(DocRundownHelper.HtmlToDoc(htmlStr, replaces), "application/vnd.openxmlformats-officedocument.wordprocessingml.document", $"Du kien thong tin {today.ToString("dd-MM-yyyy")}.docx");
        //}
        #endregion

        #region Content CRUD View

        [HttpGet]
        public async Task<IActionResult> IndexAsync([FromServices] IChannelManager channelManager,
            [FromServices] IContentStore store,
            Guid? id = null, Guid? channelId = default(Guid?), Guid? contentTypeId = null, Guid? programmeGroupId = null, bool showDetail = true, bool isEmbeded = false, ContentFilterProfile? filterProfile = null)
        {
            ViewBag.Layout = isEmbeded ? "_EmbededLayout" : "_Layout";
            ViewBag.IsEmbeded = isEmbeded;
            ViewBag.ShowDetail = showDetail || !isEmbeded;
            ViewBag.ContentLogModalView = Options?.ContentUIOptions?.ContentLogModalView ?? false;
            ViewBag.UseFullTextSearch = Options?.UseFulltext;

            ViewBag.AllowExportContentToExcel = Options?.AllowExportContentToExcel;
            ViewBag.ContentExcelTemplate = Options?.ContentUIOptions?.ContentExcelTemplate;
            ViewBag.UserName = User.GetName();
            ViewBag.ChannelId = channelId;
            ViewBag.ContentTypeId = contentTypeId;
            ViewBag.ProgrammeGroupId = programmeGroupId;

            var contentfilterMAM = User.FindFirst(c => c.Type == CoreClaimTypes.ContentFilterMAMClaimType);

            var defaultFilter = ContentFilterProfile.None.IntValue();
            if (filterProfile.HasValue)
            {
                defaultFilter = filterProfile.Value.IntValue();
            }
            else if (contentfilterMAM != null)
            {
                var valurContentFilterMAM = contentfilterMAM?.Value;
                defaultFilter = string.IsNullOrEmpty(valurContentFilterMAM) ? 0 : int.Parse(valurContentFilterMAM);
            }
            else
            {
                if (Options.EnabledDefaultFilterByCensorshipPermission)
                {
                    var checkAuthorizerApprover = await _contentManager.IsApproverAsync(_contentOptionsSnapshot.Value.Workflow.MediaCensorProviders);
                    if (checkAuthorizerApprover)
                    {
                        defaultFilter = ContentFilterProfile.ApprovalPendingByUser.IntValue();
                    }
                }
            }

            ViewBag.Filter = new AdvanceFilterModel()
            {
                FilterProfile = (ContentFilterProfile)defaultFilter
            };

            var channels = channelManager.GetAvailableChannelAsync().OrderBy(a => a.Name).ToList();
            ViewBag.Channels = channels;



            if (Options?.ContentUIOptions?.ContentColumns != null)
            {
                var contentColumns = new List<ContentColumnModel>();
                foreach (var item in Options.ContentUIOptions.ContentColumns)
                {
                    if (item.Value != null)
                    {
                        contentColumns.Add(new ContentColumnModel()
                        {
                            FieldName = item.Value.FieldName ?? item.Key,
                            Locked = item.Value.Locked,
                            Width = item.Value.Width,
                            Formatter = item.Value.Formatter,
                            Title = (string.IsNullOrEmpty(item.Value.Title) ? null : _localizer[item.Value.Title].Value),
                            ContentField = item.Value.ContentField,
                            Hidden = item.Value.Hidden,
                            Order = item.Value.Order
                        });
                    }
                }
                ViewBag.ContentColumns = contentColumns.OrderBy(a => a.Order).ToList();
            }
            ViewBag.MaterialForContent = _assetOptionsSnapshot?.Value?.MaterialOptions?.MaterialForContent ?? false;
            ViewBag.StateProviderExistBol = false;
            if (_stateProvider != null)
            {
                ViewBag.StateProviderExistBol = true;
                var materialStatus = await _stateProvider.GetStatesAsync(nameof(AssetMaterialModel.MaterialStatus));
                if (materialStatus != null && materialStatus.Count() > 0)
                {
                    var materialStatusModel = materialStatus.Select(a => new MaterialStatusViewModel(a) { }).ToList();
                    ViewBag.MaterialStatus = materialStatusModel;
                    var contentMaterialAction = _assetOptionsSnapshot?.Value?.MaterialOptions.ContentAction ?? new string[] { };
                    ViewBag.ContentMaterialAction = materialStatus.Where(a => contentMaterialAction.Contains(a.Name)).Select(a => new MaterialStatusViewModel(a) { }).ToList();
                    var materialStatusFilterOption = _assetOptionsSnapshot?.Value?.MaterialOptions?.MaterialStatusFilter;
                    if (materialStatusFilterOption?.Any() ?? false)
                    {
                        ViewBag.MaterialStatusFilter = materialStatusModel.Where(a => materialStatusFilterOption.Contains(a.Name)).ToList();
                    }
                }
            }
            var templateIds = Options?.JobTemplates?.ContentContextMenuTemplateIds ?? new Guid[] { };

            var templates = new List<JobTemplate>();
            var queueJobAuthorization = _resourceAuthorization == null ||
                await _resourceAuthorization.AuthorizeAsync("QueueJobs", ControllerContext);
            if (_templateManager != null && templateIds.Any() && queueJobAuthorization)
            {
                templates = (await _templateManager.QueryAsync()).Where(t => templateIds.Contains(t.Id)).ToList();
            }
            ViewBag.JobTemplates = templates;
            ViewBag.DefaultDownloadAssetType = Options?.AssetTypes?.Final;
            if (id.HasValue)
            {
                var viewModel = new ContentDetailViewModel()
                {
                    Id = id.Value,
                    ContentTypeId = contentTypeId

                };
                if (id != Guid.Empty)
                {
                    var content = await store.QueryContentOnly().FirstOrDefaultAsync(c => c.Id == id);

                    var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content);
                    ViewBag.IsEditable = content != null
                        && (editAuthorization).Succeeded;

                    ViewBag.AllowReadContent = content != null
                           && (await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Read, content)).Succeeded;

                    ViewBag.IsEditableMessage = editAuthorization.ToString();
                    viewModel.Content = content;
                }
                else
                {
                    ViewBag.IsEditable = false;
                    ViewBag.IsEditableMessage = _localizer["Please select a content to edit"];
                }
                try
                {
                    viewModel.UploadTypes = await _uploadTypeProvider.GetUploadTypesAsync(id.Value);
                }
                catch (Exception ex)
                {
                    viewModel.UploadTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }
                try
                {
                    viewModel.IngestTypes = await _uploadTypeProvider.GetIngestTypesAsync(id.Value);
                }
                catch (Exception ex)
                {
                    viewModel.IngestTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }

                return View(viewModel);
            }
            else
            {
                ViewBag.IsEditable = false;
            }

            return View(new ContentDetailViewModel()
            {

                ContentTypeId = contentTypeId

            });

        }

        [HttpPost]
        [Permission("Index")]
        public async Task<IActionResult> GetAllAssetForGridAsync([DataSourceRequest] DataSourceRequest request,
            AdvanceFilterModel model,
            [FromServices] IMetadataProvider metadataProvider,
            [FromServices] ContentsDbContext contentsDbContext,
            [FromServices] ITimeTracker? timeTracker = default
            )
        {
            try
            {
                using var _ = timeTracker?.BeginScope("GetAllAssetForGridAsync");
                await metadataProvider.UpdateModelFieldsAsync(FILTER_METADATA, model, default(AdvanceFilterModel), HttpContext.Request.Form, ComponentModel.FormMode.Edit);

                timeTracker?.Checkpoint("Update model field");

                var contents = (await _contentManager.QueryAsync(model, null, metadataProvider, FILTER_METADATA,
                                contentsDbContext, _contentOptionsSnapshot.Value.Workflow.MediaCensorProviders)).Include(a => a.OTT);

                timeTracker?.Checkpoint("Get contents query");
                //var episodes = (await _contentEpisodeManager.GetInfoContentEpisode());

                if (request.Filters.Count > 0)
                {
                    request.Filters.ExcludeMember("SubjectsName");
                    request.Filters.ExcludeMember("ProgrammeName");
                    request.Filters.ExcludeMember("MaterialStatus");
                    request.Filters.ExcludeMember("GroupName");
                }

                DataSourceResult dataSourceResult;

                if (Options.UseFulltext && !string.IsNullOrEmpty(model.SearchText))
                {
                    var fulltextTerm = model.SearchText.ToFullTextCondition(true, Options.IsFulltextReversedColumnsSupported);
                    var columns = Options.IsFulltextReversedColumnsSupported
                    ? "([Name], [Code], [Description], [CreatedUser], [ReversedName], [ReversedCode], [ReversedDescription])"
                    : "([Name], [Code], [Description], [CreatedUser])";
                    var fts = contentsDbContext.FtsResults.FromSqlRaw($@"
                        SELECT [KEY], [RANK]  
                        FROM CONTAINSTABLE(
                            [MediaAssets].[Content], 
                            {columns}, 
                            @fulltextTerm
                        )", new SqlParameter("@fulltextTerm", fulltextTerm)).AsNoTracking().Select(x => new { Id = x.KEY, Score = x.RANK });

                    var vm = from f in fts
                             join c in contents on f.Id equals c.Id
                             select new ContentVM
                             {
                                 Id = c.Id,
                                 Name = c.Name,
                                 Code = c.Code,
                                 Description = c.Description,
                                 ContentTypeId = c.ContentTypeId,
                                 ProgrammeId = c.ProgrammeId,
                                 Archived = c.Archived,
                                 Duration = c.Duration,
                                 Status = c.Status,
                                 CreatedUser = c.CreatedUser,
                                 ModifiedUser = c.ModifiedUser,
                                 CreatedDate = c.CreatedDate,
                                 BroadcastDate = c.BroadcastDate,
                                 OUId = c.OUId,
                                 Group = c.Group,
                                 RemovedUser = c.RemovedUser,
                                 RemovedDate = c.RemovedDate,
                                 ContentEpisode = c.Episode,
                                 OTT = c.OTT,
                                 Score = f.Score
                             };

                    var clean = from c in contentsDbContext.Contents
                                join cp in contentsDbContext.Programmes on c.ProgrammeId equals cp.Id into cpjoin
                                from p in cpjoin.DefaultIfEmpty()
                                select new ContentVM
                                {
                                    Id = c.Id,
                                    Name = c.Name,
                                    Code = c.Code,
                                    Description = c.Description,
                                    ContentTypeId = c.ContentTypeId,
                                    ContentTypeName = c.ContentType.Name ?? "",
                                    ProgrammeGroupName = p.ProgrammeGroup.Name ?? "",
                                    ProgrammeName = p.Name ?? "",
                                    ProgrammeId = c.ProgrammeId,
                                    Archived = c.Archived,
                                    Duration = c.Duration,
                                    Status = c.Status,
                                    Revision = c.Revision,
                                    CreatedUser = c.CreatedUser,
                                    ModifiedUser = c.ModifiedUser,
                                    CreatedDate = c.CreatedDate,
                                    BroadcastDate = c.BroadcastDate,
                                    OUId = c.OUId,
                                    Group = c.Group,
                                    RemovedUser = c.RemovedUser,
                                    RemovedDate = c.RemovedDate,
                                    ContentEpisode = c.Episode,
                                    OTT = c.OTT,
                                    SerializedProperties = c.SerializedProperties
                                };

                    request.Sorts.Insert(0, new SortDescriptor() { Member = "Score", SortDirection = ListSortDirection.Descending });
                    using var _1 = timeTracker?.BeginScope("Get result");
                    dataSourceResult = clean.CreateDataSourceResult<ContentVM, ContentVM>(request, null, null, vm, timeTracker, _logger);
                }
                else
                {
                    var vm = contents.Select(c => new ContentVM
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Code = c.Code,
                        Description = c.Description,
                        ContentTypeId = c.ContentTypeId,
                        ProgrammeId = c.ProgrammeId,
                        Archived = c.Archived,
                        Duration = c.Duration,
                        Status = c.Status,
                        CreatedUser = c.CreatedUser,
                        ModifiedUser = c.ModifiedUser,
                        CreatedDate = c.CreatedDate,
                        BroadcastDate = c.BroadcastDate,
                        OUId = c.OUId,
                        Group = c.Group,
                        RemovedUser = c.RemovedUser,
                        RemovedDate = c.RemovedDate,
                        ContentEpisode = c.Episode,
                        OTT = c.OTT
                    });
                    var clean = from c in contentsDbContext.Contents
                             join cp in contentsDbContext.Programmes on c.ProgrammeId equals cp.Id into cpjoin
                             from p in cpjoin.DefaultIfEmpty()
                             select new ContentVM
                             {
                                 Id = c.Id,
                                 Name = c.Name,
                                 Code = c.Code,
                                 Description = c.Description,
                                 ContentTypeId = c.ContentTypeId,
                                 ContentTypeName = c.ContentType.Name ?? "",
                                 ProgrammeGroupName = p.ProgrammeGroup.Name ?? "",
                                 ProgrammeName = p.Name ?? "",
                                 ProgrammeId = c.ProgrammeId,
                                 Archived = c.Archived,
                                 Duration = c.Duration,
                                 Status = c.Status,
                                 Revision = c.Revision,
                                 CreatedUser = c.CreatedUser,
                                 ModifiedUser = c.ModifiedUser,
                                 CreatedDate = c.CreatedDate,
                                 BroadcastDate = c.BroadcastDate,
                                 OUId = c.OUId,
                                 Group = c.Group,
                                 RemovedUser = c.RemovedUser,
                                 RemovedDate = c.RemovedDate,
                                 ContentEpisode = c.Episode,
                                 OTT = c.OTT,
                                 SerializedProperties = c.SerializedProperties,
                             };

                    using var _1 = timeTracker?.BeginScope("Get result");
                    dataSourceResult = clean.CreateDataSourceResult<ContentVM, ContentVM>(request, null, null, vm, timeTracker, _logger);
                }

                using var _2 = timeTracker?.BeginScope("Post-process result");
                if (dataSourceResult.Data is IEnumerable<ContentVM> data)
                {
                    var programmeIds = data.Select(c => c.ProgrammeId).Distinct().ToList();
                    var channels = (await _programmeManager.QueryAsync()).Include(a => a.ProgrammeChannels).ThenInclude(a => a.Channel).Where(a => programmeIds != null && programmeIds.Contains(a.Id))
                        .Where(a => a.ProgrammeChannels != null)
                        .ToDictionary(a => a.Id, a => a.ProgrammeChannels.FirstOrDefault()?.Channel?.Name);
                    try
                    {
                        var assetTypeFinal = Options?.AssetTypes?.Final ?? Guid.Empty;
                        if (assetTypeFinal == Guid.Empty)
                        {
                            _logger.LogWarning("Missing config for AssetOptions.AssetTypes(.Final)");
                        }
                        var contentIds = data.Select(c => c.Id);

                        var activeAssets = (await _activeAssetStore.FindAllAsync(a =>
                            contentIds.Contains(a.ContentId)
                            && (a.AssetTypeId == assetTypeFinal || (Options.AssetTypes.Broadcast != null && Options.AssetTypes.Broadcast.Contains(a.AssetTypeId)))
                            && (a.ActiveAsset.Status == MediaStatus.Online || a.ActiveAsset.Status == MediaStatus.Offline)
                        )).Select(a => a.ActiveAsset);

                        timeTracker?.Checkpoint("Get active assets");

                        var contentSubjects = _contentSubjectStore.Query()
                            .Where(cs => contentIds.Contains(cs.ContentId)).ToList();

                        timeTracker?.Checkpoint("Get content subjects");
                        dataSourceResult.Data = data.Select(c =>
                        {
                            var asset = activeAssets.OrderByDescending(a => a.UploadedDate.Value).FirstOrDefault(a => a.ContentId == c.Id);
                            c.PackageSize = asset?.PackageSize ?? 0;
                            c.HasActiveAsset = asset != null;
                            c.Subjects = contentSubjects.Where(cs => cs.ContentId == c.Id).Select(cs => cs.Subject).ToArray();
                            if (c.OTT != null)
                            {
                                foreach (var item in ObjectUtil.ObjectToDictionary(c.OTT, "OTT_"))
                                {
                                    c.Properties.Add(item.Key, item.Value);
                                }
                            }

                            //set channel name
                            c.ChannelName = channels.ContainsKey(c.ProgrammeId) ? channels[c.ProgrammeId] : "";

                            return c;
                        });
                        timeTracker?.Checkpoint("Mapping result");

                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Get queried content's active assets failed {ex.Message}");
                        _logger.LogTrace(ex, "Get queried content's active assets failed");
                    }
                }
                _2?.Dispose();
                _?.Dispose();
                return Json(new TracingDataSourceResult
                {
                    Data = dataSourceResult.Data,
                    Total = dataSourceResult.Total,
                    Errors = dataSourceResult.Errors,
                    TimeTracing = timeTracker?.ToString()
                });
            }
            catch (Exception ex)
            {
                return Json(new DataSourceResult() { Data = null, Total = 0, Errors = ex.Message });
            }
        }

        [Permission("Index")]
        public async Task<IActionResult> GetAllSubjectsAsync() => Json((await _subjectManager.GetAllAsync()).OrderBy(s => s.Name).ToArray());

        [HttpGet]
        public IActionResult Create(Guid lastContentId, Guid? contentTypeId, string layout = null)
        {
            ViewData["Message"] = $"{Request.PathBase}";
            ViewData["layout"] = layout;

            var vM = new ContentVM()
            {
                LastContentId = lastContentId,
                ContentTypeId = contentTypeId
            };
            return View(vM);
        }

        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> DetailAsync(Guid id, Guid? contentTypeId, [FromServices] IContentStore store)
        {
            ViewData["Message"] = $"{Request.PathBase}";

            var viewModel = new ContentDetailViewModel()
            {
                Id = id
            };
            try
            {
                if (id != Guid.Empty)
                {
                    var content = await store.Query().FirstOrDefaultAsync(c => c.Id == id);
                    viewModel.ContentTypeId = (content != null) ? content.ContentTypeId : contentTypeId;

                    var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content
                    );
                    ViewBag.IsEditable = content != null
                        && (editAuthorization).Succeeded;

                    ViewBag.AllowReadContent = content != null
                           && (await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Read, content)).Succeeded;

                    ViewBag.IsEditableMessage = editAuthorization.ToString();

                    viewModel.Content = content;
                }
                else
                {
                    ViewBag.IsEditable = false;
                    ViewBag.IsEditableMessage = _localizer["Please select a content to edit"];
                }
            }
            catch (Exception ex)
            {
                ViewData["Exception"] = $"Exception: {ex.Message}";
                ViewBag.IsEditable = true;
            }
            try
            {
                var start = DateTimeOffset.Now;

                try
                {
                    viewModel.UploadTypes = await _uploadTypeProvider.GetUploadTypesAsync(id);
                }
                catch (Exception ex)
                {
                    viewModel.UploadTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }
                try
                {
                    viewModel.IngestTypes = await _uploadTypeProvider.GetIngestTypesAsync(id);
                }
                catch (Exception ex)
                {
                    viewModel.IngestTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }
                ViewBag.Info_TimeToGetUploadTypes = TimeHelper.ToHumanDuration(DateTimeOffset.Now - start);
            }
            catch (Exception ex)
            {
                ViewData["Exception"] = $"Exception: {ex.Message}";
            }

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> EditAsync(Guid id, [FromServices] IContentStore store)
        {
            ViewData["Message"] = $"{Request.PathBase}";
            var content = await store.GetByIdAsync(id);

            if (content == null)
            {
                return NotFound("Content not found");
            }

            var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content);
            ViewBag.IsEditable = content != null
                && (editAuthorization).Succeeded;

            if (!editAuthorization.Succeeded)
            {
                ViewBag.Layout = "";
                return View("AccessDenied");
            }
            return View(content);
        }

        [HttpPost]
        [Permission("Delete")]
        public async Task<IActionResult> DeleteConfirmedAsync(Guid id, [FromForm] ContentDeleteConfirmedViewModel confirmedViewModel)
        {
            try
            {
                var result = await _contentManager.DeleteAsync(id);
                if (result.Succeeded && _jobManager != null && _templateManager != null && confirmedViewModel.ForceDelete)
                {
                    var (templateState, jobTemplate) = await _templateManager.GetByIdAsync(confirmedViewModel.JobTemplateId);
                    if (!templateState.Succeeded)
                    {
                        return JsonResponse(new OperationResult { Message = templateState.Message }.OperationSucceeded(), ActionType.Delete);
                    }
                    if (jobTemplate == null)
                    {
                        return JsonResponse(new OperationResult { Message = "Job template for request delete immediately not found" }.OperationSucceeded(), ActionType.Delete);
                    }
                    var parameters = new Dictionary<string, string>
                    {
                        ["$ExternalId"] = id.ToString()
                    };
                    var (state, job) = await _jobManager.AddAsync(new Job
                    {
                        JobTemplateId = jobTemplate.Id,
                        Name = jobTemplate.Name,
                        Description = confirmedViewModel.Description ?? jobTemplate.Description,
                        Priority = confirmedViewModel.Priority,
                        CreatedUser = User.GetName(),
                        JobState = JobState.Empty,
                        JobStatus = JobStatus.New,
                        Parameters = JsonConvert.SerializeObject(parameters)
                    });
                    if (!state.Succeeded)
                    {
                        return JsonResponse(new OperationResult { Message = state.Message }.OperationSucceeded(), ActionType.Delete);
                    }
                }
                return JsonResponse(result, ActionType.Delete);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var (state, content) = await _contentManager.DeletePreCheckAsync(id);
                var adminDeleteAuth = _resourceAuthorization == null ? OperationResult.Success : await _resourceAuthorization.AuthorizeAsync(User, ContentOperations.AdminDelete, content);
                var templateIds = Options?.JobTemplates?.ContentDeleteTemplateIds ?? new Guid[] { };
                var message = "";
                if (!adminDeleteAuth.Succeeded)
                {
                    message = _localizer["You are unauthorized to perform {0}", _localizer["Request delete immediately"]];
                }
                else
                if (_jobManager == null || _templateManager == null)
                {
                    message = _localizer["Not supported yet"];
                }
                else
                if (!templateIds.Any())
                {
                    message = _localizer["{0} option must be configure before request delete immediately", "ContentDeleteTemplateIds"];
                }
                var templates = new List<JobTemplate>();
                if (_templateManager != null && templateIds.Any())
                {
                    templates = (await _templateManager.QueryAsync()).Where(t => templateIds.Contains(t.Id)).ToList();
                }
                return View(new ContentDeleteViewModel
                {
                    Content = content,
                    DeleteAllowed = state.Succeeded,
                    Message = state.Succeeded ? "" : _localizer[state.ToString()],
                    ForceDeleteAllowed = adminDeleteAuth.Succeeded && _jobManager != null && _templateManager != null && templateIds.Any(),
                    Templates = templates,
                    ForceDeleteMessage = message
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission("Delete")]
        public async Task<IActionResult> DeleteMultipleAsync([FromQuery] Guid[] ids, [FromQuery] bool? isKplusView)
        {
            try
            {
                var query = await _contentManager.QueryAsync();
                var contents = query.Where(c => ids.Contains(c.Id)).ToList();

                IEnumerable<Guid> allowed = (await contents.AsQueryable().AuthorizeAsync(_resourceAuthorization, ContentOperations.Delete))
                    .Select(c => c.Id).ToList();
                IEnumerable<Guid> adminAllowed = (await contents.AsQueryable().AuthorizeAsync(_resourceAuthorization, ContentOperations.AdminDelete))
                    .Select(c => c.Id).ToList();

                var templateIds = Options?.JobTemplates?.ContentDeleteTemplateIds ?? new Guid[] { };
                var message = "";

                if (_jobManager == null || _templateManager == null)
                {
                    message = _localizer["Not supported yet"];
                }
                else
                if (!templateIds.Any())
                {
                    message = _localizer["{0} option must be configure before request delete immediately", "ContentDeleteTemplateIds"];
                }
                else if (!adminAllowed.Any())
                {
                    message = _localizer["You are unauthorized to perform {0}", _localizer["Request delete immediately"]];
                }
                var templates = new List<JobTemplate>();
                if (_templateManager != null && templateIds.Any())
                {
                    templates = (await _templateManager.QueryAsync()).Where(t => templateIds.Contains(t.Id)).ToList();
                }
                return View(new ContentDeleteMultipleViewModel
                {
                    Contents = contents,
                    ForceDeleteAllowed = _jobManager != null && templates.Any() && adminAllowed.Any(),
                    ForceDeleteMessage = message,
                    Templates = templates,
                    Allowed = allowed,
                    AdminAllowed = adminAllowed,
                    IsKplusView = isKplusView ?? false
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Permission("Delete")]
        public async Task<IActionResult> DeleteMultipleAsync(ContentDeleteMultipleConfirmedViewModel model)
        {
            try
            {
                var query = await _contentManager.QueryAsync();
                var contents = query.Where(c => model.Ids.Contains(c.Id)).ToList();

                IEnumerable<Guid> allowed = (await contents.AsQueryable().AuthorizeAsync(_resourceAuthorization, ContentOperations.Delete))
                    .Select(c => c.Id).ToList();
                IEnumerable<Guid> adminAllowed = (await contents.AsQueryable().AuthorizeAsync(_resourceAuthorization, ContentOperations.AdminDelete))
                    .Select(c => c.Id).ToList();

                string adminMessage = "", message = "";

                if (_jobManager == null || _templateManager == null)
                {
                    adminMessage = "Not supported yet";
                }
                else if (!adminAllowed.Any())
                {
                    adminMessage = "You are unauthorized to perform {0}";
                }
                else if (model.ForceDelete && model.JobTemplateId == Guid.Empty)
                {
                    adminMessage = "No delete template selected";
                }

                if (allowed.Any() || adminAllowed.Any())
                {
                    var removeState = await _contentManager.DeleteRangeAsync(contents.FindAll(c => allowed.Contains(c.Id) || adminAllowed.Contains(c.Id)));
                    message = removeState.Succeeded ? _localizer["Contents delete requested"] : _localizer[removeState.ToString()];
                }
                else
                {
                    message = _localizer["No content deleted"];
                }

                if (_templateManager != null && _jobManager != null && model.ForceDelete && model.JobTemplateId != Guid.Empty && adminAllowed.Any())
                {
                    // add jobs
                    var (templateState, template) = await _templateManager.ReadByIdAsync(model.JobTemplateId);
                    if (templateState.Succeeded && template != null)
                    {
                        var contentsForJob = contents.FindAll(c => adminAllowed.Contains(c.Id));
                        var parameters = new Dictionary<string, string>();
                        Guid? parentId = null;
                        if (contentsForJob.Count > 1)
                        {
                            var (state, job) = await _jobManager.AddAsync(new Job
                            {
                                JobTemplateId = model.JobTemplateId,
                                Name = template.Name,
                                Description = string.IsNullOrEmpty(model.Description)
                                    ? $"Delete multiple contents {TimeHelper.ToStringBySystemTimeZoneId(DateTimeOffset.Now, User.GetTimeZone())}"
                                    : model.Description,
                                Priority = model.Priority,
                                CreatedUser = User.GetName(),
                                JobState = JobState.Empty,
                                JobStatus = JobStatus.WaitingForChild,
                                Parameters = JsonConvert.SerializeObject(parameters)
                            });
                            parentId = job?.Id;
                        }

                        var (state1, rs) = await _jobManager.AddRangeAsync(contentsForJob.Select(a =>
                        {
                            parameters = new Dictionary<string, string> {
                                { "$ExternalId", a.Id.ToString()}
                            };
                            return new Job
                            {
                                JobTemplateId = model.JobTemplateId,
                                Name = template.Name,
                                Description = a.Code + " - " + a.Name,
                                Priority = model.Priority,
                                CreatedUser = User.GetName(),
                                JobState = JobState.Empty,
                                JobStatus = JobStatus.New,
                                Parameters = JsonConvert.SerializeObject(parameters),
                                ParentId = parentId
                            };
                        }));
                        adminMessage = state1.Succeeded ? "Succeeded" : state1.ToString();
                    }
                    else if (!templateState.Succeeded)
                    {
                        adminMessage = templateState.ToString();
                    }
                    else
                    {
                        adminMessage = "JobTemplate not found";
                    }
                }
                if (model.ForceDelete)
                {
                    message += $". {_localizer["Queue jobs status"]}: " + _localizer[adminMessage, _localizer["Request delete immediately"]];
                }
                return Json(new OperationResult { Message = message }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(null, ex.Message));
            }
        }

        [HttpGet]
        [Permission("QueueJobs")]
        public async Task<IActionResult> QueueJobsAsync([FromQuery] Guid[] ids, Guid templateId)
        {
            var (state, model) = await CreateContentJobsModelAsync(ids, templateId);
            if (state.Succeeded)
            {
                return View(model);
            }
            return View(new ContentJobsViewModel
            {
                Allowed = new List<Guid>(),
                Contents = new List<Content>(),
                Message = state.ToString()
            });
        }

        private async Task<(OperationResult State, ContentJobsViewModel Model)> CreateContentJobsModelAsync(Guid[] ids, Guid templateId)
        {
            try
            {
                IEnumerable<Guid> allowed = new List<Guid>();

                if (!ids.Any())
                {
                    throw new Exception("Select contents first");
                }

                if (templateId == Guid.Empty)
                {
                    throw new Exception("Template is required");
                }
                if (_jobManager == null || _templateManager == null)
                {
                    throw new Exception("Not supported yet");
                }

                var (templateState, template) = await _templateManager.ReadByIdAsync(templateId);
                templateState.ThrowIfNotSuccess();

                if (template == null)
                {
                    throw new Exception("Template not found");
                }

                var query = await _contentManager.QueryAsync();
                var contents = query.Where(c => ids.Contains(c.Id)).ToList();

                allowed = string.IsNullOrEmpty(template.ManualOperationRequirement) ?
                    contents.Select(c => c.Id).ToList()
                    : (await contents.AsQueryable().AuthorizeAsync(_resourceAuthorization, new ContentOperationAuthorizationRequirement { Name = template.ManualOperationRequirement }))
                    .Select(c => c.Id).ToList();
                return (OperationResult.Success, new ContentJobsViewModel
                {
                    Allowed = allowed,
                    Contents = contents,
                    Name = template.Name,
                    TemplateId = template.Id
                });
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }

        [HttpPost]
        [Permission("QueueJobs")]
        public async Task<IActionResult> QueueJobsAsync(ContentJobsViewModel model)
        {
            try
            {
                var (templateState, jobsModel) = await CreateContentJobsModelAsync(model.Ids, model.TemplateId);
                var message = "";
                if (templateState.Succeeded && jobsModel != null)
                {
                    var contentsForJob = jobsModel.Contents;
                    var parameters = new Dictionary<string, string>();
                    Guid? parentId = null;
                    if (contentsForJob.Count() > 1)
                    {
                        var (state, job) = await _jobManager.AddAsync(new Job
                        {
                            JobTemplateId = jobsModel.TemplateId,
                            Name = jobsModel.Name,
                            Description = string.IsNullOrEmpty(model.Description)
                                ? $"{jobsModel.Name} multiple contents {TimeHelper.ToStringBySystemTimeZoneId(DateTimeOffset.Now, User.GetTimeZone())}"
                                : model.Description,
                            Priority = model.Priority,
                            CreatedUser = User.GetName(),
                            JobState = JobState.Empty,
                            JobStatus = JobStatus.WaitingForChild,
                            Parameters = JsonConvert.SerializeObject(parameters)
                        });
                        parentId = job?.Id;
                    }

                    var (state1, rs) = await _jobManager.AddRangeAsync(contentsForJob.Select(a =>
                    {
                        parameters = new Dictionary<string, string> {
                                { "$ExternalId", a.Id.ToString()}
                            };
                        return new Job
                        {
                            JobTemplateId = jobsModel.TemplateId,
                            Name = jobsModel.Name,
                            Description = a.Code + " - " + a.Name,
                            Priority = model.Priority,
                            CreatedUser = User.GetName(),
                            JobState = JobState.Empty,
                            JobStatus = JobStatus.New,
                            Parameters = JsonConvert.SerializeObject(parameters),
                            ParentId = parentId
                        };
                    }));
                    message = state1.Succeeded ? "Succeeded" : state1.ToString();
                }
                else if (!templateState.Succeeded)
                {
                    message = templateState.ToString();
                }
                else
                {
                    message = "JobTemplate not found";
                }

                return Json(new OperationResult { Message = _localizer[message] }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(null, ex.Message));
            }
        }

        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> CreateMetadataAsync(Guid? id,
            Content model,
            [FromServices] IMetadataProvider metadataProvider)
        {
            try
            {
                var start = DateTime.Now;
                var formData = HttpContext.Request.Form;
                var contentCode = formData["Code"].FirstOrDefault();

                if (contentCode == null)
                {
                    throw new Exception("Code is empty!");
                }
                Guid.TryParse(formData["ProgrammeId"], out var ProgrammeId);
                var authorize = await _contentManager.CheckCreatePermission(new Content { ProgrammeId = ProgrammeId });
                authorize.ThrowIfNotSuccess();


                try
                {
                    var metadataName = Options.ContentTypes.DicValue?.FirstOrDefault(x => x.Value.Id == model.ContentTypeId).Key ?? "MAM.Content";


                    _logger.LogWarning("model" + JsonConvert.SerializeObject(model));
                    _logger.LogWarning("formData" + JsonConvert.SerializeObject(formData));
                    var item = await metadataProvider.SaveAsync<Content, Guid>(metadataName, model, formData, ComponentModel.FormMode.Create);

                    return Json(new UpdateContentJsonResult()
                    {
                        Id = item.Id,
                        Succeeded = true,
                        Message = "Created",
                        DebugMessage = "Success"
                    });
                }
                catch (Exception ex)
                {
                    return Json(new UpdateContentJsonResult()
                    {
                        //Id = result.Id,
                        Succeeded = false,
                        Message = ex.Message,
                        DebugMessage = ex.Message,
                    });
                }

            }
            catch (Exception ex)
            {
                return Json(new UpdateContentJsonResult()
                {
                    Succeeded = false,
                    Message = ex.Message,
                });
            }
        }

        [HttpPost]
        [Permission("Edit")]
        public async Task<IActionResult> UpdateMetadataAsync(Guid? id,
            Content model,
            [FromServices] IMetadataProvider metadataProvider)
        {
            try
            {

                var start = DateTime.Now;
                var formData = HttpContext.Request.Form;
                var contentCode = formData["Code"].FirstOrDefault();
                if (contentCode == null)
                {
                    throw new Exception("Code is empty!");
                }
                try
                {
                    var metadataName = Options.ContentTypes.DicValue?.FirstOrDefault(x => x.Value.Id == model.ContentTypeId).Key ?? "MAM.Content";
                    var content = await metadataProvider.SaveAsync<Content, Guid>(metadataName, model, Request.Form, ComponentModel.FormMode.Edit);
                    return Json(new UpdateContentJsonResult()
                    {
                        Id = content.Id,
                        Succeeded = true,
                        Message = "Created",
                        DebugMessage = "Success"
                    });
                }
                catch (Exception ex)
                {
                    return Json(new UpdateContentJsonResult()
                    {
                        //Id = result.Id,
                        Succeeded = false,
                        Message = ex.Message,
                        DebugMessage = ex.Message,
                    });
                }


                //var sqlOperationResult = await _dataProvider.SetValuesAsync(Options.MetadataId, id.Value, formData);
                //var result = sqlOperationResult[".netcore2.0"];
                //if (result.Succeeded)
                //{
                //    return Json(new UpdateContentJsonResult()
                //    {
                //        Id = id,
                //        Succeeded = result.Succeeded,
                //        Message = "Updated",
                //        DebugMessage = result.Message,
                //    });
                //}
                //else
                //{
                //    return Json(new UpdateContentJsonResult()
                //    {
                //        Id = id,
                //        Succeeded = result.Succeeded,
                //        Message = result.Message,
                //        DebugMessage = result.Message,
                //    });
                //}
            }
            catch (Exception ex)
            {
                return Json(new UpdateContentJsonResult()
                {
                    Succeeded = false,
                    Message = ex.Message,
                });
            }
        }

        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IEnumerable<SelectListItem>> GetEditWorkflowListItemAsync(Guid programmeId, [FromServices] IProgrammeWorkflowStore programmeWorkflowStore)
        {
            try
            {
                var wfIds = (await _contentManager.GetWorkflowsWithProgrammeAsync(programmeId)).OrderBy(a => a.Name);
                var wfSelectItems = new List<SelectListItem>();
                var defaultWf = programmeWorkflowStore.Query().Where(a => a.ProgrammeId == programmeId && a.IsDefault).FirstOrDefault();
                if (wfIds.Count() > 0)
                {
                    foreach (var temp in wfIds)
                    {
                        wfSelectItems.Add(new SelectListItem
                        {
                            Value = temp.Id.ToString(),
                            Text = temp.Name,
                            Selected = defaultWf != null && temp.Id == defaultWf.WorkflowDiagramId
                        });
                    }
                }
                return wfSelectItems;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public async Task<JsonResult> GetAllWorkflowListItemAsync([FromServices] IWorkflowDiagramStore workflowStore)
        {
            try
            {
                var wfIds = await workflowStore.FindAllAsync(a => !a.Disabled);
                var wfSelectItems = new List<SelectListItem>();
                if (wfIds.Count() > 0)
                {
                    foreach (var temp in wfIds)
                    {
                        wfSelectItems.Add(new SelectListItem
                        {
                            Value = temp.Id.ToString(),
                            Text = temp.Name
                        });
                    }
                }
                return Json(wfSelectItems);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public async Task<JsonResult> GetAllChannelAsync([FromServices] IChannelManager channelManager)
        {
            try
            {
                var channels = (await channelManager.GetAllAsync()).Where(a => !a.Disabled).OrderBy(a => a.Name);

                return Json(channels);
            }
            catch (Exception)
            {
                throw;
            }
        }


        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IEnumerable<SelectListItem>> GetAuthorizedProgrammeByGroupAsync(Guid programmeGroupId, Guid? channelId)
        {
            try
            {
                var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false && a.ProgrammeGroupId == programmeGroupId);
                if (channelId.HasValue)
                {
                    query = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId.Value));
                }



                var prSelectItems = new List<SelectListItem>();
                if (query.Count() > 0)
                {
                    foreach (var temp in query)
                    {
                        prSelectItems.Add(new SelectListItem
                        {
                            Value = temp.Id.ToString(),
                            Text = temp.Name
                        });
                    }
                }
                return prSelectItems;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public async Task<JsonResult> GetAllProgrammeAsync(Guid? channelId, Guid? programmeGroupId)
        {
            var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false);
            if (channelId.HasValue)
            {
                query = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId.Value));
            }
            if (programmeGroupId.HasValue)
            {
                query = query.Where(p => p.ProgrammeGroupId == programmeGroupId.Value);
            }
            var result = query.OrderBy(a => a.Name);

            return Json(result);
        }
        [HttpGet]
        [Permission("Index")]
        public async Task<JsonResult> GetAuthorizedProgrammesAsync(Guid? channelId)
        {
            var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false);
            if (channelId.HasValue)
            {
                query = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId.Value));
            }
            var result = query.OrderBy(a => a.Name);

            return Json(result);
        }
        [HttpGet]
        [Permission("Index")]
        public async Task<JsonResult> GetAuthorizedGroupsAsync([FromServices] ISecurityGroupStore<Groups, Users, Roles> groupStore)
        {
            var result = await groupStore.Query().AuthorizeAsync(_resourceAuthorization, new OperationAuthorizationRequirement { Name = "ListContent" });
            return Json(result);
        }
        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> GenerateCodeAsync(Guid programmeId)
        {
            var code = await _contentManager.GenerateCodeAsync(programmeId);
            return Content(code);
        }

        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> GetProgrammeAsync(Guid programmeId)
        {
            var prog = (await _programmeManager.GetByIdAsync(programmeId)).EditItem;
            return Json(prog ?? new Programme());
        }

        [HttpPost]
        [Permission(nameof(Create))]
        public bool CheckContentHasFile(Guid contentId) => _contentManager.CheckContentHasFile(contentId);

        [HttpPost]
        public async Task<IActionResult> ArchiveAsync(Guid[] ids)
        {
            var rs = await _contentManager.MarkAsArchivedAsync(ids);
            return Json(rs.ToJsonSafetyResult());
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public async Task<bool> CheckContentNameExistAsync(string name, Guid programmeId, Guid? contentId)
        {
            var _checkOption = Options?.SecurityOptions?.CheckDuplicateContentName;
            var _checkDayAgo = Options?.SecurityOptions?.CheckDuplicateContentNameDayAgo;
            if (string.IsNullOrEmpty(_checkOption))
            {
                return true;
            }
            var exist = (await _contentManager.QueryAsync())
                    .FirstOrDefault(
                        a => (_checkOption.Equals("Programme"))
                            ? (a.ProgrammeId == programmeId && a.Name.Equals(name) && a.Status != MediaStatus.Removed)
                            && (!_checkDayAgo.HasValue || _checkDayAgo.HasValue && a.CreatedDate >= DateTimeOffset.Now.AddDays(-_checkDayAgo.Value))
                            : (a.Name.Equals(name) && a.Status != MediaStatus.Removed)
                    );
            if ((exist != null && !contentId.HasValue) || (exist != null && contentId.HasValue && exist.Id != contentId))
            {
                return false;
            }
            return true;
        }
        #endregion Content CRUD View

        #region Content Documents

        [HttpGet]
        public async Task<ActionResult> ViewDocAsync(Guid contentId)
        {
            try
            {
                ViewData["Message"] = $"{Request.PathBase}";
                var content = (await _contentManager.GetAsync(contentId)).Value;
                var lstAssetVM = new List<AssetModel>();
                if (content != null)
                {
                    lstAssetVM.AddRange(await _mediaAssetService.LstAssetByTypeIdAsync(contentId, Options.AssetTypes.Docs));
                    var model = new PreviewAndApproveViewModel()
                    {
                        ContentId = contentId,
                        AssetVMs = lstAssetVM,
                        ProviderId = Options.Workflow.MediaCensorProvidersJoined,
                        WorkflowId = (await _workflowStore.GetByExternalIdAsync(contentId)).Value.Id
                    };

                    return View(model);
                }
                else
                {
                    throw new NullReferenceException();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission(nameof(ViewDocAsync))]
        public async Task<List<AssetModel>> GetAllAssetForContentByAssetTypeAsync(Guid contentId, Guid assetTypeId) => await _mediaAssetService.LstAssetByTypeIdAsync(contentId, assetTypeId);

        [HttpPost]
        [Permission(nameof(ViewDocAsync))]
        public async Task<List<string>> GetLstDocsUrlAsync(Guid assetId) => await _mediaAssetService.LstDocsUrlAsync(assetId);

        #endregion Content Documents

        #region Preview & Download

        [HttpGet]
        public async Task<IActionResult> PreviewWithApproveAsync(Guid id)
        {
            try
            {
                var content = (await _contentManager.GetAsync(id)).Value;

                if (content != null)
                {
                    var model = new PreviewAndApproveViewModel()
                    {
                        ContentId = id,
                        AssetVMs = (await _mediaAssetService.GetLstActivatedAssetAsync(id))
                        .Select(a => new AssetModel
                        {
                            Id = a.Id,
                            AssetTypeId = a.AssetTypeId,
                            ContentId = a.ContentId,
                            FileName = a.FileName,
                            Name = a.Name,
                            Path = a.FileName,
                            UploadedDate = a.UploadedDate
                        }).ToList(),
                        ProviderId = Options.Workflow.MediaCensorProvidersJoined,
                        WorkflowId = (await _workflowStore.GetByExternalIdAsync(id)).Value.Id
                    };
                    return View(model);
                }
                else
                {
                    return NotFound("Content not found");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<IActionResult> PreviewAsync(Guid id)
        {
            try
            {
                var content = (await _contentManager.GetAsync(id)).Value;

                if (content != null)
                {
                    var model = new PreviewAndApproveViewModel()
                    {
                        ContentId = id,
                        AssetVMs = (await _mediaAssetService.GetLstActivatedAssetAsync(id))
                        .Select(a => new AssetModel
                        {
                            Id = a.Id,
                            AssetTypeId = a.AssetTypeId,
                            ContentId = a.ContentId,
                            FileName = a.FileName,
                            Name = a.Name,
                            Path = a.FileName,
                            UploadedDate = a.UploadedDate
                        }).ToList(),
                        ProviderId = Options.Workflow.MediaCensorProvidersJoined,
                        WorkflowId = (await _workflowStore.GetByExternalIdAsync(id)).Value.Id
                    };
                    return View(model);
                }
                else
                {
                    return NotFound("Content not found");
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<IActionResult> PreviewAndApproveAsync(Guid id, string? mode)
        {
            try
            {
                ViewData["Message"] = $"{Request.PathBase}";
                ViewData["Mode"] = mode;
                _logger.LogDebug("[PreviewAndApprove] Da vao Preview");
                var content = (await _contentManager.GetAsync(id)).Value;

                ViewBag.AllowApprovalAsset = content != null
                          && (await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.ApprovalAsset, content)).Succeeded;
                _logger.LogDebug("[PreviewAndApprove] Get content done");
                if (content != null)
                {
                    var assetTypes = new List<Guid>();
                    assetTypes.AddRange(Options.AssetTypes.Production ?? new Guid[] { });
                    assetTypes.AddRange(Options.AssetTypes.Broadcast ?? new Guid[] { });
                    //if (Options.IsShowAssetTypesDistribution)
                    //{
                    //    assetTypes.AddRange(Options.AssetTypes.Distribution ?? new Guid[] { });
                    //}
                    if (Options.IsDisabledDistributionDisplay == null || Options.IsDisabledDistributionDisplay == false)
                    {
                        assetTypes.AddRange(Options.AssetTypes.Distribution ?? new Guid[] { });
                    }

                    var assetTypeIds = assetTypes.Where(t => t != Guid.Empty).Distinct().ToArray();

                    var displayAssetName = _assetOptionsSnapshot.Value.AssetUIOptions?.DisplayAssetName;
                    var model = new PreviewAndApproveViewModel()
                    {
                        ContentId = id,
                        AssetVMs = (await _mediaAssetService.GetLstActivatedAssetAsync(id))
                        .Select(a => new AssetModel
                        {
                            Id = a.Id,
                            AssetTypeId = a.AssetTypeId,
                            ContentId = a.ContentId,
                            FileName = a.FileName,
                            Name = displayAssetName.HasValue && displayAssetName == DisplayAssetName.OriginFileName ? a.OriginFileName : a.Name,
                            Path = a.FileName,
                            UploadedDate = a.UploadedDate
                        }).Where(a => assetTypeIds.Contains(a.AssetTypeId.Value))
                        .OrderBy(a => !a.IsActivated).ThenByDescending(a => a.UploadedDate)
                        .ToList(),
                        ProviderId = Options.Workflow.MediaCensorProvidersJoined,
                        WorkflowId = (await _workflowStore.GetByExternalIdAsync(id)).Value.Id
                    };
                    _logger.LogDebug("[PreviewAndApprove] Done gan model");
                    return View(model);
                }
                else
                {
                    return NotFound("Content not found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug("[PreviewAndApprove]" + ex.StackTrace);
                throw;
            }
        }

        [HttpGet]
        [Permission("PreviewAndApprove")]
        public async Task<IActionResult> CensorshipAsync(Guid id)
        {
            try
            {
                _logger.LogDebug("[Censorship] Da vao Preview");
                var content = (await _contentManager.GetAsync(id)).Value;
                _logger.LogDebug("[Censorship] Get content done");
                if (content != null)
                {
                    ViewBag.Rating = content.Rating;
                    ViewData["providers"] = Options.Workflow.MediaCensorProvidersJoined;
                    var (state, workflow) = await _workflowStore.GetByExternalIdAsync(id);
                    if (state.Succeeded && workflow != null)
                    {
                        ViewData["id"] = workflow.Id;
                    }
                    else
                    {
                        ViewData["id"] = Guid.Empty;
                    }
                    _logger.LogDebug("[Censorship] Done gan model");
                    return View();
                }
                else
                {
                    return NotFound("Content not found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug("[PreviewAndApprove]" + ex.StackTrace);
                throw;
            }
        }

        /// <summary>
        /// Lấy tất cả các asset highres của 1 content
        /// </summary>
        /// <param name="contentId"></param>
        /// <returns></returns>
        [HttpGet]
        [Permission("PreviewAndApprove")]
        public async Task<List<AssetPreviewApproveModel>> GetAllAssetForContentAsync(Guid contentId)
        {
            var assetTypes = new List<Guid>();
            assetTypes.AddRange(Options.AssetTypes.Production ?? new Guid[] { });
            assetTypes.AddRange(Options.AssetTypes.Broadcast ?? new Guid[] { });

            assetTypes.Add(Options.AssetTypes.Docs);

            if (!Options.IsDisabledDistributionDisplay)
            {
                assetTypes.AddRange(Options.AssetTypes.Distribution ?? new Guid[] { });

            }
            var typeWeb = Options.AssetTypes.Web;


            var assetTypeIds = assetTypes.Where(t => t != Guid.Empty).Distinct().ToArray();
            var status = new MediaStatus[] { MediaStatus.Online, MediaStatus.Offline, MediaStatus.Processing };

            var displayAssetName = _assetOptionsSnapshot.Value.AssetUIOptions?.DisplayAssetName;
            var excludeReferenceTypes = new ReferenceType[] { ReferenceType.Default, ReferenceType.ProductReference, ReferenceType.ProductLink, ReferenceType.ProductPart };
            var result = _assetStore.Query()
                .Where(a => a.ContentId == contentId && status.Contains(a.Status)
                    && a.AssetTypeId.HasValue && (assetTypeIds.Contains(a.AssetTypeId.Value) || (a.AssetTypeId == typeWeb && !a.ReferenceAssetId.HasValue)))
                .Where(a => (!a.ReferenceAssetId.HasValue || !a.ReferenceType.HasValue || excludeReferenceTypes.Contains(a.ReferenceType.Value)))
                .ToList();

            var assetTypeIdsForApproval = new List<Guid>();
            assetTypeIdsForApproval.AddRange(_assetOptionsSnapshot.Value.AssetTypes.SupportedMultipleActive ?? new Guid[] { });
            var content = (await _contentManager.GetAsync(contentId)).Value;

            var hasAuthorizerApprovalAssets = content != null
                      && (await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.ApprovalAsset, content)).Succeeded;
            var assetIds = result.Select(a => a.Id).ToArray();


            var assetHdId = result.Where(m => m.AssetTypeId == _assetOptionsSnapshot.Value.AssetTypes.Final && _mediaAssetService.CheckAssetIsActivated(contentId, m.Id)).Select(m => m.Id).FirstOrDefault();
            var resultModel = result.Select(a => new AssetPreviewApproveModel
            {
                Id = a.Id,
                AssetTypeId = a.AssetTypeId,
                AssetTypeName = a.AssetType?.Name,
                ContentId = a.ContentId,
                FileName = a.FileName,
                PackageSize = a.PackageSize,
                Name = displayAssetName.HasValue && displayAssetName == DisplayAssetName.OriginFileName ? a.OriginFileName : a.Name,
                Path = a.FileName,
                OriginFileName = a.OriginFileName,
                UploadedDate = a.UploadedDate,
                IsActivated = _mediaAssetService.CheckAssetIsActivated(contentId, a.Id),
                MediaAsset = _mediaAssetService.GetMediaAssetAsync(a.Id).Result,
                FileExtension = (a.OriginFileName != null && a.OriginFileName.Length > 0) ? Path.GetExtension(a.OriginFileName).Replace(".", "") : "",
                Status = a.Status,
                ApprovalState = a.ApprovalState,
                HasAuthorizerApprovalAssets = hasAuthorizerApprovalAssets,
                SupportApprovalMultiAsset = assetTypeIdsForApproval.Contains(a.AssetTypeId.Value),
                WebVttPath = Url.Action("SubOverview", new { id = a.Id, area = "MediaAssets", controller = "Asset" }),
                FinalVideoStream = Url.Action("StreamPreview", new { id = assetHdId, area = "MediaAssets", controller = "Asset" })


            })
            .OrderBy(a => !a.IsActivated).ThenByDescending(a => a.UploadedDate)
            .ToList();
            var webRefs = _assetStore.Query().Where(a => (contentId == Guid.Empty || a.ContentId == contentId) && assetIds.Contains(a.ReferenceAssetId.Value)
            && (a.AssetTypeId == _assetOptionsSnapshot.Value.AssetTypes.Web)).Select(a => a.ReferenceAssetId).ToList();
            resultModel = resultModel.Select(a => { a.HasLowres = webRefs.Contains(a.Id); return a; }).ToList();
            var HideInActivatedAsset = Options.ContentUIOptions.HideInActiveAsset;
            var isAdministrator = _currentUserAccessor.ClaimsPrincipal.IsAdministrator();
            if (HideInActivatedAsset == true && isAdministrator == false)
            {
                return resultModel.Where(a => a.IsActivated).ToList();
            }
            return resultModel;
        }

        /// <summary>
        /// Get stream of lowres from highres Id
        /// </summary>
        /// <param name="id">highres asset id</param>
        /// <returns></returns>
        [HttpGet]
        [Permission("PreviewAndApprove")]
        public async Task<FileStreamResult> StreamPreviewAsync(Guid id)
        {
            try
            {
                var (State, fs, fileName) = await _mediaAssetService.GetFileStreamAsync(id, Options.AssetTypes.Web);
                return File(fs, "video/mp4");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //[HttpGet]
        //public async Task<FileStreamResult> DownloadLowresAsync(Guid assetId) {
        //    try {
        //        var id = await _mediaAssetService.GetPreviewAssetIdAsync(assetId);
        //        var result = await _mediaAssetService.GetFileStream(id);
        //        return File(result.fs, "video/mp4", result.fileName);
        //    }
        //    catch (Exception ex) {
        //        throw ex;
        //        //return null;
        //    }
        //}
        //[HttpGet]
        //public async Task<FileStreamResult> DownloadHighresAsync(Guid assetId) {
        //    try {
        //        var result = await _mediaAssetService.GetFileStream(assetId);
        //        return File(result.fs, "video/mp4", result.fileName);
        //    }
        //    catch (Exception ex) {
        //        throw ex;
        //        //return null;
        //    }
        //}
        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<bool> CheckHighresHasLowresAsync(Guid highresId)
        {
            var result = await _mediaAssetService.GetPreviewAssetIdAsync(highresId);
            return result == Guid.Empty ? false : true;
        }

        [HttpPost]
        [Permission("SetAssetActive")]
        public async Task<OperationResult> SetAssetActiveAsync(MediaAssets.Data.ContentActiveAsset contentActiveAsset)
        {
            try
            {
                var (state, content) = await _contentManager.GetByIdAsync(contentActiveAsset.ContentId);
                var mediaAsset = await _mediaAssetService.GetMediaAssetAsync(contentActiveAsset.ActiveAssetId);
                if (mediaAsset != null)
                {
                    content.Duration = mediaAsset.Duration ?? 0;
                    var result = await _contentManager.UpdateAsync(content);
                    if (!result.Succeeded)
                    {
                        return OperationResult.Failed(null, "Can't update content!");
                    }
                }
                state = await _mediaAssetService.SetAssetActiveAsync(contentActiveAsset);
                if (!state.Succeeded && state.Exception != null)
                {
                    return OperationResult.Failed(null, state.Exception.Message + (state.Exception.InnerException?.Message ?? "") + state.Exception.StackTrace);
                }
                return state;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(null, ex.Message + ex.StackTrace);
            }
        }

        [HttpPost]
        [Permission("DeleteAsset")]
        public async Task<OperationResult> DeleteFileAsync(Guid assetId) => await _mediaAssetService.DeleteFileAsync(assetId);
        [HttpPost]
        [Permission("AcceptAsset")]
        public async Task<OperationResult> UpdateStateAssetsAsync(List<Guid> assetIds, ApprovalStatus state)
        {

            return await _assetStore.UpdateRangeApprovalStateAsync(assetIds, state);
        }


        #endregion Preview & Download

        #region Comment

        [HttpGet]
        [Permission("PreviewAndApprove")]
        public List<SceneViewModel> GetScenesAsync(Guid assetId)
        {
            if (assetId == Guid.Empty)
            {
                return new List<SceneViewModel>();
            }
            return _sceneManager.GetSceneCommentsByAsset(assetId);
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> AddSceneAsync(SceneViewModel viewModel)
        {
            try
            {
                var lstSceneComment = new List<MediaAssets.Data.SceneComment>
                {
                    new MediaAssets.Data.SceneComment
                    {
                        Text = viewModel.Text,
                        CommentAt = DateTime.Now,
                        CommentBy = _currentUserAccessor.ClaimsPrincipal.GetName()
                    }
                };
                var (State, Value) = await _sceneStore.AddAsync(new MediaAssets.Data.Scene
                {
                    AssetId = viewModel.AssetId,
                    SceneTypeId = _sceneManager.GetCommentSceneTypeAsync().Result.Id,
                    StartOffset = viewModel.Markin,
                    Duration = viewModel.Markout - viewModel.Markin,
                    SceneComment = lstSceneComment
                });
                return State;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> UpdateSceneAsync(SceneViewModel viewModel)
        {
            try
            {
                var result = new OperationResult();
                var scene = await _sceneStore.GetByIdAsync((Guid)viewModel.SceneId);
                var sceneComment = _sceneCommentStore.Query().Where(a => a.SceneId == viewModel.SceneId).FirstOrDefault();
                sceneComment.Text = viewModel.Text;
                sceneComment.LastEditBy = _currentUserAccessor.ClaimsPrincipal.GetName();
                sceneComment.LastEditAt = DateTime.Now;
                var result1 = await _sceneCommentStore.UpdateAsync(sceneComment);
                if (result1 == OperationResult.Success)
                {
                    scene.StartOffset = viewModel.Markin;
                    scene.Duration = viewModel.Markout - viewModel.Markin;
                    result = await _sceneStore.UpdateAsync(scene);
                }
                return result;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> DeleteSceneAsync(SceneViewModel viewModel)
        {
            try
            {
                var result = new OperationResult();
                var scene = await _sceneStore.GetByIdAsync((Guid)viewModel.SceneId);
                var sceneComment = _sceneCommentStore.Query().Where(a => a.SceneId == viewModel.SceneId).FirstOrDefault();

                var result1 = await _sceneCommentStore.DeleteAsync(sceneComment);
                if (result1 == OperationResult.Success)
                {
                    result = await _sceneStore.DeleteAsync(scene);
                }
                return result;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        #endregion Comment

        [Permission("Index")]
        [HttpGet]
        public async Task<IActionResult> OTTExtensionAsync(Guid id)
        {
            ViewData["ContentId"] = id;
            ViewData["ContentName"] = _contentManager.GetByIdAsync(id).Result.EditItem.Name;
            var rtMd = new Content()
            {
                Id = id
            };
            rtMd.OTT = (await _oTTManager.GetInfoOTT(id)).Value;
            rtMd.Episode = _contentEpisodeManager.GetInfoContentEpisode(id).Result.Value;

            return View(rtMd);
        }

        [Permission("Edit")]
        [HttpPost]
        public virtual async Task<IActionResult> UpdateOTTextensionAsync(Content model, [FromServices] IMetadataProvider metadataProvider)
        {

            try
            {
                var aggregate = await metadataProvider.SaveAsync<Content, Guid>(EXTENDED_METADATA, model, Request.Form, ComponentModel.FormMode.Edit);
                return Json(new { resultOTT = true, resultContentE = true });
            }
            catch (Exception ex)
            {
                return Json(new { Message = ex.Message, StackTrace = ex.StackTrace });
            }

        }

        //[Permission(nameof(IndexAsync))]
        //[HttpGet]
        //public async Task<IActionResult> OTTDetailsAsync(Guid contentId)
        //{
        //	ViewData["ContentId"] = contentId;
        //	ViewData["ContentName"] = _contentManager.GetByIdAsync(contentId).Result.EditItem.Name;
        //	var rs = _oTTManager.GetInfoOTT(contentId);
        //	if (rs.Result.Value != null)
        //	{
        //		var rsMd = rs.Result.Value;
        //		OTTViewModel oTTViewModel = new OTTViewModel()
        //		{
        //			Id = rsMd.Id,
        //			StartDate = rsMd.StartDate,
        //			EndDate = rsMd.EndDate,
        //			RunsCount = rsMd.RunsCount,
        //			Enabled = rsMd.Enabled
        //		};
        //		return View(oTTViewModel);
        //	}
        //	var rtMd = new OTTViewModel()
        //	{
        //		Id = contentId
        //	};
        //	return View(rtMd);
        //}
        //[Permission(nameof(IndexAsync))]
        //[HttpGet]
        //public async Task<IActionResult> ContentEpisodeAsync(Guid contentId)
        //{
        //	ViewData["ContentId"] = contentId;
        //	ViewData["ContentName"] = _contentManager.GetByIdAsync(contentId).Result.EditItem.Name;
        //	var rs = _contentEpisodeManager.GetInfoContentEpisode(contentId);
        //	if (rs.Result.Value != null)
        //	{
        //		var rsMd = rs.Result.Value;
        //		ContentEpisodeViewModel contentEpisodeViewModel = new ContentEpisodeViewModel()
        //		{
        //			Id = rsMd.Id,
        //			Cast = rsMd.Cast,
        //			ContentSeriesId = rsMd.ContentSeriesId,
        //			Director = rsMd.Director,
        //			EpisodeNumber = rsMd.EpisodeNumber,
        //			RunsCount = rsMd.RunsCount,
        //			ShortSummaryEN = rsMd.ShortSummaryEN,
        //			ShortSummaryVI = rsMd.ShortSummaryVI,
        //			SubtitleEN = rsMd.SubtitleEN,
        //		    SubtitleVI = rsMd.SubtitleVI,
        //			SummaryEN = rsMd.SummaryEN,
        //			SummaryVI = rsMd.SummaryVI,
        //			TitleEN = rsMd.TitleEN,
        //			TitleVI = rsMd.TitleVI
        //		};
        //		return View(contentEpisodeViewModel);
        //	}
        //	var cEMd = new ContentEpisodeViewModel()
        //	{
        //		Id = contentId
        //	};
        //	return View(cEMd);
        //}
        //[HttpPost]
        //[Permission(nameof(IndexAsync))]
        //public virtual async Task<IActionResult> UpdateOTTAsync(OTTViewModel model)
        //{
        //	if (!ModelState.IsValid)
        //	{
        //		return View();
        //	}
        //	OTT oTT = new OTT()
        //	{
        //		Id = model.Id,
        //		StartDate = model.StartDate,
        //		EndDate = model.EndDate,
        //		RunsCount = model.RunsCount,
        //		Enabled = model.Enabled
        //	};
        //	try
        //	{
        //		var ottExs = _oTTManager.GetByIdAsync(model.Id).Result.EditItem;
        //		if (ottExs != null)
        //		{
        //			ottExs.StartDate = model.StartDate;
        //			ottExs.EndDate = model.EndDate;
        //			ottExs.RunsCount = model.RunsCount;
        //			ottExs.Enabled = model.Enabled;
        //			var rs = _oTTManager.UpdateAsync(ottExs);
        //			return Json(new { rs.Result.Message, rs.Result.Succeeded });
        //		}
        //		else
        //		{
        //			var rs = _oTTManager.AddAsync(oTT);
        //			return Json(new {rs.Result.State.Message,rs.Result.State.Succeeded });
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		return Json(new { Message = ex.Message, ex.StackTrace });
        //	}
        //}
        //[HttpPost]
        //[Permission(nameof(IndexAsync))]
        //public virtual async Task<IActionResult> UpdateContentEpisodeAsync(ContentEpisodeViewModel model)
        //{
        //	if (!ModelState.IsValid)
        //	{
        //		return View();
        //	}
        //	ContentEpisode contE  = new ContentEpisode()
        //	{
        //		Id = model.Id,
        //		Cast = model.Cast,
        //		ContentSeriesId = model.ContentSeriesId,
        //		Director = model.Director,
        //		EpisodeNumber = model.EpisodeNumber,
        //		RunsCount = model.RunsCount,
        //		ShortSummaryEN = model.ShortSummaryEN,
        //		ShortSummaryVI = model.ShortSummaryVI,
        //		SubtitleEN = model.SubtitleEN,
        //		SubtitleVI = model.SubtitleVI,
        //		SummaryEN = model.SummaryEN,
        //		SummaryVI = model.SummaryVI,
        //		TitleEN = model.TitleEN,
        //		TitleVI = model.TitleVI
        //	};
        //	try
        //	{
        //		var ceExs = _contentEpisodeManager.GetByIdAsync(model.Id).Result.EditItem;
        //		if (ceExs != null)
        //		{
        //			ceExs.RunsCount = model.RunsCount;
        //			ceExs.ShortSummaryEN = model.ShortSummaryEN;
        //			ceExs.ShortSummaryVI = model.ShortSummaryVI;
        //			ceExs.SubtitleEN = model.SubtitleEN;
        //			ceExs.SubtitleVI = model.SubtitleVI;
        //			ceExs.SummaryEN = model.SummaryEN;
        //			ceExs.SummaryVI = model.SummaryVI;
        //			ceExs.TitleEN = model.TitleEN;
        //			ceExs.TitleVI = model.TitleVI;
        //			ceExs.ContentSeriesId = model.ContentSeriesId;
        //			ceExs.Cast = model.Cast;
        //			ceExs.Director = model.Director;
        //			ceExs.EpisodeNumber = model.EpisodeNumber;
        //			var rs = _contentEpisodeManager.UpdateAsync(ceExs);
        //			return Json(new { rs.Result.Message, rs.Result.Succeeded });
        //		}
        //		else
        //		{
        //			var rs = _contentEpisodeManager.AddAsync(contE);
        //			return Json(new { rs.Result.State.Message, rs.Result.State.Succeeded });
        //		}
        //	}
        //	catch (Exception ex)
        //	{
        //		return Json(new { Message = ex.Message, ex.StackTrace });
        //	}
        //}
        //[HttpPost]
        //[Permission(nameof(IndexAsync))]
        //public virtual async Task<IActionResult> DeleteOTTAsync(Guid ottId)
        //{
        //	try
        //	{
        //		var rs = _oTTManager.DeleteByIdAsync(ottId);
        //		return Json(new { rs.Result.Message, rs.Result.Succeeded });
        //	}
        //	catch (Exception ex)
        //	{
        //		return Json(new {Message = ex.Message, ex.StackTrace });
        //	}
        //}
        //[HttpPost]
        //[Permission(nameof(IndexAsync))]
        //public virtual async Task<IActionResult> DeleteContentEpisodeAsync(Guid contentEpisodeId)
        //{
        //	try
        //	{
        //		var rs = _contentEpisodeManager.DeleteByIdAsync(contentEpisodeId);
        //		return Json(new { rs.Result.Message, rs.Result.Succeeded });
        //	}
        //	catch (Exception ex)
        //	{
        //		return Json(new {Message = ex.Message, ex.StackTrace });
        //	}
        //}


        #region Preview and Approve
        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> AddCaptionAsync(SceneViewModel viewModel)
        {
            try
            {
                var lstSceneComment = new List<MediaAssets.Data.SceneCaption>
                {
                    new MediaAssets.Data.SceneCaption
                    {
                        Text = viewModel.Text,
                        CommentAt = DateTime.Now,
                        CommentBy = _currentUserAccessor.ClaimsPrincipal.GetName()
                    }
                };
                var (State, Value) = await _sceneStore.AddAsync(new MediaAssets.Data.Scene
                {
                    AssetId = viewModel.AssetId,
                    SceneTypeId = _sceneManager.GetCommentSceneTypeAsync().Result.Id,
                    StartOffset = viewModel.Markin,
                    Duration = viewModel.Markout - viewModel.Markin,
                    SceneCaptions = lstSceneComment
                });
                return State;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> AddCutSceneAsync(SceneViewModel viewModel)
        {
            try
            {
                var lstSceneComment = new List<MediaAssets.Data.SceneCaption>
                {
                    new MediaAssets.Data.SceneCaption
                    {
                        Text = viewModel.Text,
                        CommentAt = DateTime.Now,
                        CommentBy = _currentUserAccessor.ClaimsPrincipal.GetName(),
                        MarkCut = "true",
                    }
                };
                var (State, Value) = await _sceneStore.AddAsync(new MediaAssets.Data.Scene
                {
                    AssetId = viewModel.AssetId,
                    SceneTypeId = _sceneManager.GetCommentSceneTypeAsync().Result.Id,
                    StartOffset = viewModel.Markin,
                    Duration = viewModel.Markout - viewModel.Markin,
                    SceneCaptions = lstSceneComment
                });
                return State;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> UpdateCaptionAsync(SceneViewModel viewModel)
        {
            try
            {
                var result = new OperationResult();
                var scene = await _sceneStore.GetByIdAsync((Guid)viewModel.SceneId);
                var sceneCaption = _sceneCaptionStore.Query().Where(a => a.SceneId == viewModel.SceneId).FirstOrDefault();
                sceneCaption.Text = viewModel.Text;
                var result1 = await _sceneCaptionStore.UpdateAsync(sceneCaption);
                if (result1 == OperationResult.Success)
                {
                    scene.StartOffset = viewModel.Markin;
                    scene.Duration = viewModel.Markout - viewModel.Markin;
                    result = await _sceneStore.UpdateAsync(scene);
                }
                return result;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> DeleteCaptionAsync(SceneViewModel viewModel)
        {
            try
            {
                var result = new OperationResult();
                var scene = await _sceneStore.GetByIdAsync((Guid)viewModel.SceneId);
                var sceneCaption = _sceneCaptionStore.Query().Where(a => a.SceneId == viewModel.SceneId).FirstOrDefault();

                var result1 = await _sceneCaptionStore.DeleteAsync(sceneCaption);
                var sceneComments = _sceneCommentStore.Query().Where(a => a.SceneId == viewModel.SceneId);
                foreach (var item in sceneComments)
                {
                    await _sceneCommentStore.DeleteByIdAsync(item.Id);
                }
                if (result1 == OperationResult.Success)
                {
                    result = await _sceneStore.DeleteAsync(scene);
                }
                return result;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpGet]
        [Permission("PreviewAndApprove")]
        public async Task<IActionResult> GetAllScenesOfAssetAsync(Guid? assetId = null)
        {
            if (assetId == Guid.Empty)
            {
                return null;
            }
            try
            {
                var webType = _assetOptionsSnapshot.Value.AssetTypes.Web;
                var webAssetId = await _assetStore.Query()
                    .Where(a => a.AssetTypeId == webType && a.ReferenceAssetId == assetId)
                    .Select(a => a.Id)
                    .FirstOrDefaultAsync();

                var assetIds = new List<Guid>();
                if (assetId != null && assetId != Guid.Empty) { assetIds.Add((Guid)assetId); }
                if (webAssetId != Guid.Empty) { assetIds.Add(webAssetId); }

                var sceneTypeComment = await _sceneManager.GetCommentSceneTypeAsync();
                if (sceneTypeComment != null)
                {
                    var scenes = (await _sceneManager.QueryAsync())
                    .Where(s => assetIds.Contains(s.AssetId))
                    .Where(a => a.SceneTypeId == sceneTypeComment.Id)
                    .OrderBy(a => a.StartOffset)
                    .ToList()
                    ;
                    foreach (var item in scenes)
                    {
                        item.SceneComment = (_sceneCommentStore.Query().Where(a => a.SceneId == item.Id)).OrderBy(a => a.CommentAt)
                            .Select(a => new MediaAssets.Data.SceneComment()
                            {
                                Id = a.Id,
                                CommentAt = a.CommentAt,
                                CommentBy = a.CommentBy,
                                Culture = a.Culture,
                                LastEditAt = a.LastEditAt,
                                LastEditBy = a.LastEditBy,
                                SceneId = a.SceneId,
                                Text = a.Text
                            })
                            .ToList()
                            ;
                        item.SceneCaptions = _sceneCaptionStore.Query().Where(a => a.SceneId == item.Id)
                            .Select(a => new MediaAssets.Data.SceneCaption()
                            {
                                Id = a.Id,
                                CaptionStyleId = a.CaptionStyleId,
                                Culture = a.Culture,
                                Event = a.Event,
                                People = a.People,
                                Place = a.Place,
                                SceneId = a.SceneId,
                                Text = a.Text,
                                Time = a.Time,
                                CommentAt = a.CommentAt,
                                CommentBy = a.CommentBy,
                                LastEditAt = a.LastEditAt,
                                LastEditBy = a.LastEditBy,
                                MarkCut = a.MarkCut,
                            })
                            .ToList();
                    }
                    return Json(new { Succeeded = true, Data = scenes, Exception = "" });
                }
                else
                {
                    return Json(new { Succeeded = false, Data = "", Exception = new Exception("Scene type Comment id null") });
                }
            }
            catch (Exception ex)
            {
                return Json(new { Succeeded = false, Data = "", Exception = ex });
                throw;
            }
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> AddSceneCommentAsync(SceneViewModel viewModel)
        {
            try
            {
                var (State, Value) = await _sceneCommentStore.AddAsync(new MediaAssets.Data.SceneComment
                {
                    CommentAt = DateTime.Now,
                    CommentBy = _currentUserAccessor.ClaimsPrincipal.GetName(),
                    SceneId = viewModel.SceneId.Value,
                    Text = viewModel.Text
                });
                return State;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> UpdateSceneCommentAsync(Guid sceneCommentId, string text)
        {
            try
            {
                var sceneComment = await _sceneCommentStore.GetByIdAsync(sceneCommentId);
                if (sceneComment != null)
                {
                    sceneComment.Text = text;
                    sceneComment.LastEditAt = DateTime.Now;
                    sceneComment.LastEditBy = _currentUserAccessor.ClaimsPrincipal.GetName();
                }
                var State = await _sceneCommentStore.UpdateAsync(sceneComment);
                return State;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        [HttpPost]
        [Permission("PreviewAndApprove")]
        public async Task<OperationResult> DeleteSceneCommentAsync(Guid id)
        {
            try
            {
                var State = await _sceneCommentStore.DeleteByIdAsync(id);
                return State;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        #endregion

        [HttpPost]
        [Permission(nameof(Operations.Update))]
        public async Task<IActionResult> RestoreMultipleByStatusAsync(Guid[] ids)
        {
            try
            {
                var contents = (await _contentManager.QueryAsync()).Where(a => ids.Contains(a.Id)).ToList();
                if (contents.Any())
                {
                    var update = await _contentManager.RestoreMultipleByStatusAsync(ids);
                    return Json(update);
                }
                else
                {
                    return Json(OperationResult.Failed(null, _localizer["Contents not found"]));
                }
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex, ex.Message));
            }
        }


        #region metadata for vod
        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> GetContentByIdAsync(Guid id)
        {
            var (state, content) = await _contentManager.GetByIdAsync(id);
            //var content3 = await store.QueryContentOnly().FirstOrDefaultAsync(c => c.Id == id);
            if (state.Succeeded)
            {
                if (content != null)
                {

                    var contentModel = new
                    {
                        Name = content.Name,
                        SerializedProperties = content.SerializedProperties,
                        Subjects = content.ContentSubjects?.Select(m => m.SubjectId).ToList(),
                        ProgrammeId = content.ProgrammeId,
                        Episode = content.Episode != null ? new
                        {
                            Id = content.Episode.Id,
                            YearProduction = content.Episode.YearProduction,
                            SerializedProperties = content.Episode.SerializedProperties
                        } : null


                    };
                    return Json(contentModel);
                }

                return Json(new ContentDetailViewModel() { });
            }
            return BadRequest();
        }

        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> GetContentByParentIdAsync(Guid id)
        {
            var content = (await _contentManager.QueryAsync()).Where(m => m.ParentId == id).OrderByDescending(m => m.CreatedDate).Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() });


            return Json(content);
        }
        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> GetContentByProgrammeAsync(Guid programmeId)
        {
            var contentTypeId = Options.ContentTypes.DicValue?.FirstOrDefault(x => x.Value.Name.Equals("MAM.ContentContainer")).Value.Id;
            if (contentTypeId != null)
            {
                var content = (await _contentManager.QueryAsync())
                    .Where(m => m.ProgrammeId == programmeId && m.ContentTypeId == contentTypeId && m.Status != MediaStatus.Removed)
                    .OrderByDescending(m => m.CreatedDate)
                    .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() });
                return Json(content);
            }

            return NoContent();



        }
        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> GetProgrammeGroupByProgrammeAsync(Guid programmeId)
        {
            var (state, programme) = (await _programmeManager.ReadByIdAsync(programmeId));
            return Json(programme?.ProgrammeGroupId);

        }

        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> GetCollectionsByContainerIdAsync(Guid id)
        {
            try
            {
                var contentTypeId = Options.ContentTypes.DicValue?.FirstOrDefault(x => x.Value.Name.Equals("MAM.ContentCollection")).Value.Id;
                var collectionIds = (await _contentEpisodeManager.QueryAsync())
                    .Where(c => !string.IsNullOrEmpty(
                    ContentDbFunctions.JsonValue(c.SerializedProperties, "lax $.ContainerId"))
                    && ContentDbFunctions.JsonValue(c.SerializedProperties, $"lax $.ContainerId") == id.ToString());
                if (collectionIds.Any())
                {
                    var collectionList = (await _contentManager.QueryAsync())
                        .Where(m => m.ContentTypeId == contentTypeId && collectionIds.Select(c => c.Id).Contains(m.Id) && m.Status != MediaStatus.Removed)
                        .OrderByDescending(m => m.CreatedDate)
                        .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() });
                    return Json(collectionList);
                }
                return Json(new List<SelectList>());
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpGet]
        [Permission("Index")]
        public async Task<JsonResult> GetAllProgrammeGroupAsync(Guid? channelId, Guid? programmeId)
        {
            var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false);
            var group = await _programmeGroupManager.QueryAsync();
            if (channelId.HasValue)
            {
                var programmeGroupsId = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId.Value) && p.ProgrammeGroupId != null).Select(p => p.ProgrammeGroupId);
                group = group.Where(m => programmeGroupsId.Contains(m.Id));
            }
            if (programmeId.HasValue)
            {
                var programme = query.Where(a => a.Id == programmeId).FirstOrDefault();
                group = group.Where(g => g.Id == (programme.ProgrammeGroupId ?? Guid.Empty));
            }
            var result = group.OrderBy(a => a.Name);
            return Json(result);
        }

        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> GetOptionByFieldNameAsync(string metadataName, string fieldsetName, string fieldName,
            [FromServices] IMetadataProvider metadataProvider)
        {
            try
            {
                var fieldsets = await metadataProvider.GetMetadataFieldSetsAsync(metadataName, new Content(), null, FormMode.Details);
                var fieldset = fieldsets.Fieldsets.FirstOrDefault(f => f.Name == fieldsetName);
                var fieldModel = fieldset?.MetadataFields.Where(m => m.Name == fieldName).FirstOrDefault();
                if (fieldModel != null)
                {
                    var option = fieldModel.SerializedValueOptions;
                    var data = JsonConvert.DeserializeObject<List<OriginModel>>(option);
                    return Json(data);
                }
                return Json(new List<OriginModel>());
            }
            catch
            {
                return BadRequest();
            }
        }
        #endregion
        #region  Kplus       
        [HttpPost]
        [Permission("Index")]
        public async Task<IActionResult> GetAllAssetForGrid_KplusAsync([DataSourceRequest] DataSourceRequest request,
            AdvanceFilterModel model,
            [FromServices] IMetadataProvider metadataProvider,
            [FromServices] ContentsDbContext contentsDbContext,
            [FromServices] ITimeTracker? timeTracker = default
            )
        {
            try
            {
                using var _ = timeTracker?.BeginScope("GetAllAssetForGrid_KplusAsync");
                var requestModel = new List<RequestFilterModel>();
                if (request.Filters.Count > 0)
                {
                    request.Filters.ExcludeMember("SubjectsName");
                    request.Filters.ExcludeMember("ProgrammeName");
                    request.Filters.ExcludeMember("ProgrammeGroupName");
                    request.Filters.ExcludeMember("MaterialStatus");
                    request.Filters.ExcludeMember("GroupName");
                    request.Filters.ExcludeMember("Episode_Origin");

                    var resultreq = request.Filters.ToList();
                    if (Options?.ContentUIOptions?.ContentColumns != null)
                    {
                        foreach (var item in Options.ContentUIOptions.ContentColumns)
                        {
                            if (item.Value != null && (item.Value.Searchable ?? false))
                            {
                                var distor = request.Filters.SelectMemberDescriptors().Where(f => f.Member == item.Key).FirstOrDefault();
                                if (distor != null)
                                {
                                    requestModel.Add(new RequestFilterModel { PropertyName = distor.Member, PropertyValue = distor.Value?.ToString() ?? "" });
                                }
                                request.Filters.ExcludeMember(item.Value.FieldName ?? item.Key);
                            }
                        }
                    }
                }
                timeTracker?.Checkpoint("Prepare filter");
                await metadataProvider.UpdateModelFieldsAsync(FILTER_METADATA, model, default(AdvanceFilterModel), HttpContext.Request.Form, ComponentModel.FormMode.Edit);
                timeTracker?.Checkpoint("Update model fields");

                var contents = (await _contentManager.QueryAsync(model, requestModel, metadataProvider, FILTER_METADATA,
                                contentsDbContext, _contentOptionsSnapshot.Value.Workflow.MediaCensorProviders))
                                .Include(a => a.OTT);

                timeTracker?.Checkpoint("Query contents");

                DataSourceResult dataSourceResult;

                if (Options.UseFulltext && !string.IsNullOrEmpty(model.SearchText))
                {
                    model.Prefix = true;
                    var fulltextTerm = model.SearchText.ToFullTextCondition(true, Options.IsFulltextReversedColumnsSupported);
                    var columns = Options.IsFulltextReversedColumnsSupported
                    ? "([Name], [Code], [Description], [CreatedUser], [ReversedName], [ReversedCode], [ReversedDescription])"
                    : "([Name], [Code], [Description], [CreatedUser])";

                    var fts = contentsDbContext.FtsResults.FromSqlRaw($@"
                        SELECT [KEY], [RANK]  
                        FROM CONTAINSTABLE(
                            [MediaAssets].[Content], 
                            {columns}, 
                            @fulltextTerm
                        )", new SqlParameter("@fulltextTerm", fulltextTerm)).AsNoTracking().Select(x => new { Id = x.KEY, Score = x.RANK });

                    var vm = from f in fts
                             join c in contents on f.Id equals c.Id
                             select new ContentVM
                             {
                                 Id = c.Id,
                                 Name = c.Name,
                                 Code = c.Code,
                                 Description = c.Description,
                                 ContentTypeId = c.ContentTypeId,
                                 ProgrammeId = c.ProgrammeId,
                                 Archived = c.Archived,
                                 Duration = c.Duration,
                                 Status = c.Status,
                                 CreatedUser = c.CreatedUser,
                                 ModifiedUser = c.ModifiedUser,
                                 CreatedDate = c.CreatedDate,
                                 BroadcastDate = c.BroadcastDate,
                                 OUId = c.OUId,
                                 Group = c.Group,
                                 RemovedUser = c.RemovedUser,
                                 RemovedDate = c.RemovedDate,
                                 ContentEpisode = c.Episode,
                                 OTT = c.OTT,
                                 Score = f.Score
                             };
               
                    var clean = from f in fts
                                join c in contentsDbContext.Contents on f.Id equals c.Id
                                join cp in contentsDbContext.Programmes on c.ProgrammeId equals cp.Id into cpjoin
                                from p in cpjoin.DefaultIfEmpty()
                                select new ContentVM
                                {
                                    Id = c.Id,
                                    Name = c.Name,
                                    Code = c.Code,
                                    Description = c.Description,
                                    ContentTypeId = c.ContentTypeId,
                                    ContentTypeName = c.ContentType.Name ?? "",
                                    ProgrammeGroupName = p.ProgrammeGroup.Name ?? "",
                                    ProgrammeName = p.Name ?? "",
                                    ProgrammeId = c.ProgrammeId,
                                    Archived = c.Archived,
                                    Duration = c.Duration,
                                    Status = c.Status,
                                    Revision = c.Revision,
                                    CreatedUser = c.CreatedUser,
                                    ModifiedUser = c.ModifiedUser,
                                    CreatedDate = c.CreatedDate,
                                    BroadcastDate = c.BroadcastDate,
                                    OUId = c.OUId,
                                    Group = c.Group,
                                    RemovedUser = c.RemovedUser,
                                    RemovedDate = c.RemovedDate,
                                    ContentEpisode = c.Episode,
                                    OTT = c.OTT,
                                    SerializedProperties = c.SerializedProperties,
                                    Score = f.Score
                                };

                    request.Sorts.Insert(0, new SortDescriptor() { Member = "Score", SortDirection = ListSortDirection.Descending });
                    using var _1 = timeTracker?.BeginScope("Get result");
                    dataSourceResult = clean.CreateDataSourceResult<ContentVM, ContentVM>(request, null, null, vm, timeTracker, _logger);
                }
                else
                {
                    var vm = contents.Select(c => new ContentVM
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Code = c.Code,
                        Description = c.Description,
                        ContentTypeId = c.ContentTypeId,
                        ProgrammeId = c.ProgrammeId,
                        Archived = c.Archived,
                        Duration = c.Duration,
                        Status = c.Status,
                        CreatedUser = c.CreatedUser,
                        ModifiedUser = c.ModifiedUser,
                        CreatedDate = c.CreatedDate,
                        BroadcastDate = c.BroadcastDate,
                        OUId = c.OUId,
                        Group = c.Group,
                        RemovedUser = c.RemovedUser,
                        RemovedDate = c.RemovedDate,
                        ContentEpisode = c.Episode,
                        OTT = c.OTT
                    });
                    var clean = from c in contentsDbContext.Contents
                                join cp in contentsDbContext.Programmes on c.ProgrammeId equals cp.Id into cpjoin
                                from p in cpjoin.DefaultIfEmpty()
                                select new ContentVM
                                {
                                    Id = c.Id,
                                    Name = c.Name,
                                    Code = c.Code,
                                    Description = c.Description,
                                    ContentTypeId = c.ContentTypeId,
                                    ContentTypeName = c.ContentType.Name ?? "",
                                    ProgrammeGroupName = p.ProgrammeGroup.Name ?? "",
                                    ProgrammeName = p.Name ?? "",
                                    ProgrammeId = c.ProgrammeId,
                                    Archived = c.Archived,
                                    Duration = c.Duration,
                                    Status = c.Status,
                                    Revision = c.Revision,
                                    CreatedUser = c.CreatedUser,
                                    ModifiedUser = c.ModifiedUser,
                                    CreatedDate = c.CreatedDate,
                                    BroadcastDate = c.BroadcastDate,
                                    OUId = c.OUId,
                                    Group = c.Group,
                                    RemovedUser = c.RemovedUser,
                                    RemovedDate = c.RemovedDate,
                                    ContentEpisode = c.Episode,
                                    OTT = c.OTT,
                                    SerializedProperties = c.SerializedProperties,
                                };

                    using var _1 = timeTracker?.BeginScope("Get result");
                    dataSourceResult = clean.CreateDataSourceResult<ContentVM, ContentVM>(request, null, null, vm, timeTracker, _logger);
                }

                timeTracker?.Checkpoint("Get DataSourceResult");
                using var _2 = timeTracker?.BeginScope("Post-process result");
                if (dataSourceResult.Data is IEnumerable<ContentVM> data)
                {
                    try
                    {
                        var programmeIds = data.Select(c => c.ProgrammeId).Distinct().ToList();
                        var channels = (await _programmeManager.QueryAsync()).Include(a => a.ProgrammeChannels)
                            .ThenInclude(a => a.Channel).Where(a => programmeIds != null && programmeIds.Contains(a.Id))
                            .Where(a => a.ProgrammeChannels != null)
                            .ToDictionary(a => a.Id, a => a.ProgrammeChannels.FirstOrDefault()?.Channel?.Name);
                        var assetTypeFinal = Options?.AssetTypes?.Final ?? Guid.Empty;
                        if (assetTypeFinal == Guid.Empty)
                        {
                            _logger.LogWarning("Missing config for AssetOptions.AssetTypes(.Final)");
                        }
                        var contentIds = data.Select(c => c.Id);
                        var activeAssets = (await _activeAssetStore.FindAllAsync(a =>
                            contentIds.Contains(a.ContentId)
                            && (a.AssetTypeId == assetTypeFinal || (Options.AssetTypes.Broadcast != null && Options.AssetTypes.Broadcast.Contains(a.AssetTypeId)))
                            && (a.ActiveAsset.Status == MediaStatus.Online || a.ActiveAsset.Status == MediaStatus.Offline)
                        )).Select(a => a.ActiveAsset);
                        timeTracker?.Checkpoint("Get active assets");

                        var contentSubjects = _contentSubjectStore.Query()
                            .Where(cs => contentIds.Contains(cs.ContentId)).ToList();
                        timeTracker?.Checkpoint("Get content subjects");
                        dataSourceResult.Data = data.Select(c =>
                        {
                            var asset = activeAssets.OrderByDescending(a => a.UploadedDate.Value).FirstOrDefault(a => a.ContentId == c.Id);
                            var anyAsset = _assetStore.Query().Any(a => a.ContentId == c.Id);
                            c.IsNew = !anyAsset;
                            c.PackageSize = asset?.PackageSize ?? 0;
                            c.HasActiveAsset = asset != null;
                            c.Subjects = contentSubjects.Where(cs => cs.ContentId == c.Id).Select(cs => cs.Subject).ToArray();

                            var storageLabels = activeAssets.Where(m => m.ContentId == c.Id
                            && Options.ContentUIOptions.AssetTypesDisplay.Any()
                            && Options.ContentUIOptions.AssetTypesDisplay.ToList().Contains(m.AssetTypeId.Value)).Select(m => m.AssetType.Description);

                            c.Properties.Add("storage", string.Join(", ", storageLabels.Distinct()));
                            if (!c.Properties.ContainsKey("IsFinalFileAvailable"))
                            {
                                c.Properties.Add("IsFinalFileAvailable", asset != null);
                            }




                            if (c.OTT != null)
                            {
                                foreach (var item in ObjectUtil.ObjectToDictionary(c.OTT, "OTT_"))
                                {
                                    c.Properties.Add(item.Key, item.Value);
                                }
                            }
                            if (c.ContentEpisode != null)
                            {
                                foreach (var item in ObjectUtil.ObjectToDictionary(c.ContentEpisode, "Episode_"))
                                {
                                    if (!item.Key.Contains("Properties") && !item.Key.Contains("SerializedProperties") && item.Value != null)
                                    {
                                        c.Properties.Add(item.Key, item.Value.ToString());
                                    }
                                    else
                                    {
                                        if (item.Key.Contains("Episode_Properties") && item.Value != null)
                                        {
                                            foreach (var i in c.ContentEpisode.Properties)
                                            {
                                                if (i.Value != null)
                                                {
                                                    c.Properties.Add($"Episode_{i.Key}", i.Value);
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                            c.ChannelName = channels.ContainsKey(c.ProgrammeId) ? channels[c.ProgrammeId] : "";

                            return c;
                        });
                        timeTracker?.Checkpoint("Map data");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Get queried content's active assets failed {ex.Message}");
                        _logger.LogTrace(ex, "Get queried content's active assets failed");
                    }
                }
                _2?.Dispose();
                _?.Dispose();

                return Json(new TracingDataSourceResult
                {
                    Data = dataSourceResult.Data,
                    Total = dataSourceResult.Total,
                    Errors = dataSourceResult.Errors,
                    TimeTracing = timeTracker?.ToString()
                });
            }
            catch (Exception ex)
            {
                return Json(new DataSourceResult() { Data = null, Total = 0, Errors = ex.Message });
            }
        }
        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> Detail_KplusAsync(Guid id, Guid? contentTypeId, [FromServices] IContentStore store)
        {
            ViewData["Message"] = $"{Request.PathBase}";

            var viewModel = new ContentDetailViewModel()
            {
                Id = id,
                ContentTypeId = contentTypeId
            };
            try
            {
                if (id != Guid.Empty)
                {
                    var content = store.Query().Where(m => m.Id == id).FirstOrDefault();
                    ViewBag.ProgrammeGroupId = content?.Programme?.ProgrammeGroupId;
                    viewModel.ContentTypeId = (content != null) ? content.ContentTypeId : contentTypeId;

                    var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content
                    );
                    ViewBag.IsEditable = content != null
                        && (editAuthorization).Succeeded;

                    ViewBag.AllowReadContent = content != null
                           && (await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Read, content)).Succeeded;

                    ViewBag.IsEditableMessage = editAuthorization.ToString();

                    viewModel.Content = content;

                    ViewBag.ADDLSubgenre = new Guid[0];
                    JToken addSubgenreVal;
                    if (content != null && content.Episode != null)
                    {
                        content.Episode.Properties.TryGetValue("ADDLSubGenres", out addSubgenreVal);
                        if (addSubgenreVal != null)
                        {
                            ViewBag.ADDLSubgenre = addSubgenreVal;
                        }
                    }

                }
                else
                {
                    ViewBag.IsEditable = false;
                    ViewBag.IsEditableMessage = _localizer["Please select a content to edit"];
                }
            }
            catch (Exception ex)
            {
                ViewBag.IsEditable = true;
            }
            try
            {
                var start = DateTimeOffset.Now;

                try
                {
                    viewModel.UploadTypes = await _uploadTypeProvider.GetUploadTypesAsync(id);
                }
                catch (Exception ex)
                {
                    viewModel.UploadTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }
                try
                {
                    viewModel.IngestTypes = await _uploadTypeProvider.GetIngestTypesAsync(id);
                }
                catch (Exception ex)
                {
                    viewModel.IngestTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }
                ViewBag.Info_TimeToGetUploadTypes = TimeHelper.ToHumanDuration(DateTimeOffset.Now - start);
            }
            catch (Exception ex)
            {
                ViewBag.UploadMessage = ex.Message;
            }

            return View(viewModel);
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public IActionResult Create_Kplus(Guid lastContentId, Guid? contentTypeId, string layout = null)
        {
            ViewData["Message"] = $"{Request.PathBase}";
            ViewData["layout"] = layout;

            var vM = new ContentVM()
            {
                LastContentId = lastContentId,
                ContentTypeId = contentTypeId
            };

            return View(vM);
        }
        [HttpGet]
        [Permission("Edit")]
        public async Task<IActionResult> Edit_KplusAsync(Guid id, [FromServices] IContentStore store)
        {
            ViewData["Message"] = $"{Request.PathBase}";
            var content = await store.GetByIdAsync(id);

            if (content == null)
            {
                return NotFound("Content not found");
            }
            if (_contentOptionsSnapshot.Value.DisabledSelectProgrammeGroupInCreate)
            {
                if (string.IsNullOrEmpty(content["ProgrammeGroupId"]?.ToString()))
                {
                    content["ProgrammeGroupId"] = content.Programme?.ProgrammeGroupId;
                }
            }
            ViewBag.ProgrammeGroupId = content.Programme.ProgrammeGroupId;
            var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content);
            ViewBag.IsEditable = content != null
                && (editAuthorization).Succeeded;
            if (!editAuthorization.Succeeded)
            {
                ViewBag.Layout = "";
                return View("AccessDenied");
            }



            ViewBag.ADDLSubgenre = new Guid[0];
            JToken addSubgenreVal;
            if (content.Episode != null)
            {
                content.Episode.Properties.TryGetValue("ADDLSubGenres", out addSubgenreVal);
                if (addSubgenreVal != null)
                {
                    ViewBag.ADDLSubgenre = addSubgenreVal;
                }
            }

            return View(content);
        }
        [HttpGet]
        [Permission("Delete")]
        public async Task<IActionResult> Delete_KplusAsync(Guid id)
        {
            try
            {
                var (state, content) = await _contentManager.DeletePreCheckAsync(id);
                var adminDeleteAuth = _resourceAuthorization == null ? OperationResult.Success : await _resourceAuthorization.AuthorizeAsync(User, ContentOperations.AdminDelete, content);
                var templateIds = Options?.JobTemplates?.ContentDeleteTemplateIds ?? new Guid[] { };
                var message = "";
                if (!adminDeleteAuth.Succeeded)
                {
                    message = _localizer["You are unauthorized to perform {0}", _localizer["Request delete immediately"]];
                }
                else
                if (_jobManager == null || _templateManager == null)
                {
                    message = _localizer["Not supported yet"];
                }
                else
                if (!templateIds.Any())
                {
                    message = _localizer["{0} option must be configure before request delete immediately", "ContentDeleteTemplateIds"];
                }
                var templates = new List<JobTemplate>();
                if (_templateManager != null && templateIds.Any())
                {
                    templates = (await _templateManager.QueryAsync()).Where(t => templateIds.Contains(t.Id)).ToList();
                }
                return View(new ContentDeleteViewModel
                {
                    Content = content,
                    DeleteAllowed = state.Succeeded,
                    Message = state.Succeeded ? "" : _localizer[state.ToString()],
                    ForceDeleteAllowed = adminDeleteAuth.Succeeded && _jobManager != null && _templateManager != null && templateIds.Any(),
                    Templates = templates,
                    ForceDeleteMessage = message
                });
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission("Index")]
        public async Task<JsonResult> GetProgrammeByProgrammeGroupKplusAsync(Guid? channelId, Guid programmeGroupId)
        {
            try
            {
                var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false && (programmeGroupId == Guid.Empty || a.ProgrammeGroupId == programmeGroupId));
                if (channelId.HasValue)
                {
                    query = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId.Value));
                }



                var prSelectItems = new List<SelectListItem>();
                if (query.Count() > 0)
                {
                    foreach (var temp in query)
                    {
                        prSelectItems.Add(new SelectListItem
                        {
                            Value = temp.Id.ToString(),
                            Text = temp.Name
                        });
                    }
                }
                return Json(prSelectItems);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpGet]
        public async Task<IActionResult> ImportEtereAsync()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ImportEtereAsync([FromBody] ContentEtere model, [FromQuery] Guid channelId, [FromQuery] Guid workflowId,
           [FromServices] IContentStore store, [FromServices] IAssetLocatorStore assetLocatorStore,
           [FromServices] IAssetStore assetStore,
           [FromServices] ISceneStore sceneStore,
           [FromServices] IWorkflowService workflowService,
           [FromServices] IContentActiveAssetStore contentActiveAssetStore,
           [FromServices] IWorkflowStore workflowStore)
        {
            try
            {
                var storageLocation = _contentOptionsSnapshot.Value.MappingStorageEtere ?? new Dictionary<string, Guid>();

                var assetType = _contentOptionsSnapshot.Value.MappingAssetTypeEtere ?? new Dictionary<string, Guid>();
                var content = await store.Query().Where(a => a.Code == model.Code).FirstOrDefaultAsync();

                if (content != null)
                {

                }
                else
                {
                    var programme = (await _programmeManager.QueryAsync()).Where(a => a.Code == model.Code).FirstOrDefault();
                    var programmeId = Guid.Empty;
                    if (programme != null)
                    {
                        programmeId = programme.Id;
                    }
                    else
                    {
                        var (stateProgramme, resultProgramme) = await _programmeManager.CreateAsync(new Programme()
                        {
                            Name = model.Name,
                            Code = model.Code,
                            CreatedUser = User.GetName(),
                            CreatedDate = DateTime.Now,
                            ProgrammeChannels = new List<ProgrammeChannel>()
                            {
                                new ProgrammeChannel()
                                {
                                    ChannelId = channelId,
                                }
                            },
                        });

                        if (!stateProgramme.Succeeded)
                        {
                            return Ok(new ContentClone()
                            {
                                Name = model.Code ?? "",
                                Validate = StatusClone.Error,
                                Message = stateProgramme.ToString()
                            });
                        }
                        else
                        {
                            programmeId = resultProgramme.Id;
                        }
                    }
                    //crete content
                    var contentNew = new Content()
                    {
                        Name = model.Name,
                        Code = model.Code,
                        CreatedUser = User.GetName(),
                        CreatedDate = DateTime.Now,
                        BroadcastDate = DateTime.Now,
                        Duration = model.Duration,
                        ProgrammeId = programmeId,
                        OUId = !string.IsNullOrEmpty(_currentUserAccessor.ClaimsPrincipal.GetManagedOUId()) ? Guid.Parse(_currentUserAccessor.ClaimsPrincipal.GetManagedOUId()) : null,

                    };

                    var (state, result) = await store.AddAsync(contentNew);
                    if (!state.Succeeded)
                    {
                        return Ok(new ContentClone()
                        {
                            Name = model.Code ?? "",
                            Validate = StatusClone.Error,
                            Message = state.ToString()
                        });
                    }
                    else
                    {
                        //attact workflow
                        var workflow = await workflowService.WorkflowAttachAsync(result.Id, workflowId, ExternalType.Content);
                        if (workflow == null)
                        {
                            return Ok(new ContentClone()
                            {
                                Name = model.Code ?? "",
                                Validate = StatusClone.Error,
                                Message = ""
                            });
                        }
                        //create asset
                        var assets = model.Assets;
                        //get asset HD
                        var assetTypeHD = _assetOptionsSnapshot.Value.AssetTypes.Final;
                        var assetHD = assets.Where(a => assetType.ContainsKey(a.DeviceId.ToString()) && assetType[a.DeviceId.ToString()] == assetTypeHD).FirstOrDefault();
                        if (assetHD != null)
                        {
                            var asset = new Asset()
                            {
                                Name = assetHD.FileName,
                                ContentId = result.Id,
                                AssetTypeId = assetType[assetHD.DeviceId.ToString()],
                                Status = MediaStatus.Online,
                                FileName = assetHD.FileName,
                                UploadedUser = User.GetName(),
                                UploadedDate = DateTime.Now,
                                OriginFileName = assetHD.FileName,
                                MediaAsset = new MediaAsset()
                                {
                                    Duration = model.Duration,
                                    MarkIn = model.MarkIn,
                                    MarkOut = model.MarkOut,
                                }
                            };
                            var (stateAsset, resultAsset) = await assetStore.AddAsync(asset);
                            if (!stateAsset.Succeeded)
                            {
                                return Ok(new ContentClone()
                                {
                                    Name = model.Code ?? "",
                                    Validate = StatusClone.Error,
                                    Message = stateAsset.ToString()
                                });
                            }
                            else
                            {

                                //add asset locator
                                var assetLocator = new AssetLocator()
                                {
                                    AssetId = resultAsset.Id,
                                    StorageLocationId = storageLocation[assetHD.DeviceId.ToString()],
                                    Path = assetHD.FileName,
                                    UploadedDate = DateTime.Now,
                                };
                                var (stateAssetLocator, resultAssetLocator) = await assetLocatorStore.AddAsync(assetLocator);
                                if (!stateAssetLocator.Succeeded)
                                {
                                    return Ok(new ContentClone()
                                    {
                                        Name = model.Code ?? "",
                                        Validate = StatusClone.Error,
                                        Message = stateAssetLocator.ToString()
                                    });
                                }
                                else
                                {
                                    //active asset
                                    var activeAsset = new ContentActiveAsset()
                                    {
                                        ActiveAssetId = resultAsset.Id,
                                        ContentId = result.Id,
                                        AssetTypeId = assetType[assetHD.DeviceId.ToString()],
                                    };
                                    var (stateActiveAsset, resultActiveAsset) = await _activeAssetStore.AddAsync(activeAsset);
                                }
                                //change state workflow
                                var optionsOrder = new OptionCollection {
                                                { "WorkflowId", result.Id},
                                                { "ActivityId", _contentOptionsSnapshot.Value.EtereImportActivityId},
                                                { "State", TaskState.Succeeded},
                                                { "User", User.GetName()},
                                };
                                var stateNode = await _workflowService.SetWorkStateAsync(optionsOrder);

                                if (stateNode == null)
                                {
                                    return Ok(new ContentClone()
                                    {
                                        Name = model.Code ?? "",
                                        Validate = StatusClone.Error,
                                        Message = "Error Update node Upload"
                                    });
                                }

                                //change state workflow
                                var optionsThumbnail = new OptionCollection {
                                                { "WorkflowId", result.Id},
                                                { "ActivityId", _contentOptionsSnapshot.Value.EtereThubmnailActivityId},
                                                { "State", TaskState.Pending},
                                                { "User", User.GetName()},
                                };
                                var stateNodeThubmnail = await _workflowService.SetWorkStateAsync(optionsThumbnail);

                                if (stateNodeThubmnail == null)
                                {
                                    return Ok(new ContentClone()
                                    {
                                        Name = model.Code ?? "",
                                        Validate = StatusClone.Error,
                                        Message = "Error Update Thumbnail"
                                    });
                                }


                                //file lowres
                                var assetTypeLowres = _assetOptionsSnapshot.Value.AssetTypes.Web;
                                var assetLowres = assets.Where(a => assetType.ContainsKey(a.DeviceId.ToString()) && assetType[a.DeviceId.ToString()] == assetTypeLowres).FirstOrDefault();
                                if (assetLowres != null)
                                {
                                    var assetLow = new Asset()
                                    {
                                        Name = assetLowres.FileName,
                                        ContentId = contentNew.Id,
                                        AssetTypeId = assetType[assetLowres.DeviceId.ToString()],
                                        Status = MediaStatus.Online,
                                        FileName = assetLowres.FileName,
                                        UploadedUser = User.GetName(),
                                        UploadedDate = DateTime.Now,
                                        OriginFileName = assetLowres.FileName,
                                        ReferenceAssetId = resultAsset.Id,
                                    };
                                    var (stateAssetLow, resultAssetLow) = await assetStore.AddAsync(assetLow);
                                    if (!stateAssetLow.Succeeded)
                                    {
                                        return Ok(new ContentClone()
                                        {
                                            Name = model.Code ?? "",
                                            Validate = StatusClone.Error,
                                            Message = stateAssetLow.ToString()
                                        });
                                    }
                                    else
                                    {
                                        var assetLocatorLow = new AssetLocator()
                                        {
                                            AssetId = resultAssetLow.Id,
                                            StorageLocationId = storageLocation[assetLowres.DeviceId.ToString()],
                                            Path = assetLowres.FileName,
                                            UploadedDate = DateTime.Now,
                                        };
                                        var (stateAssetLocatorLow, resultAssetLocatorLow) = await assetLocatorStore.AddAsync(assetLocatorLow);
                                        if (!stateAssetLocator.Succeeded)
                                        {
                                            return Ok(new ContentClone()
                                            {
                                                Name = model.Code ?? "",
                                                Validate = StatusClone.Error,
                                                Message = stateAssetLocator.ToString()
                                            });
                                        }
                                        else
                                        {
                                            //active asset
                                            var activeAssetLow = new ContentActiveAsset()
                                            {
                                                ActiveAssetId = resultAssetLow.Id,
                                                ContentId = contentNew.Id,
                                                AssetTypeId = assetType[assetLowres.DeviceId.ToString()],
                                            };
                                            var (stateActiveAssetLow, resultActiveAssetLow) = await _activeAssetStore.AddAsync(activeAssetLow);
                                        }
                                    }
                                }

                                //add scenes
                                var scenes = model.Scenes;
                                var sceneNeedAdd = new List<Scene>();
                                foreach (var item in scenes)
                                {
                                    var scene = new Scene()
                                    {
                                        AssetId = resultAsset.Id,
                                        SceneTypeId = _contentOptionsSnapshot.Value.EtereSceneTypeId,
                                        StartOffset = item.Markin,
                                        Duration = item.Markout - item.Markin,
                                        SceneCaptions = new List<SceneCaption>()
                                        {
                                            new SceneCaption()
                                            {
                                                Text = item.Description,
                                            }
                                        },
                                    };
                                    sceneNeedAdd.Add(scene);

                                }
                                if (sceneNeedAdd.Count > 0)
                                {
                                    var stateScene = await _sceneStore.AddRangeAsync(sceneNeedAdd.ToArray());
                                }

                            }
                        }

                    }
                }
                return Ok(new ContentClone()
                {
                    Name = model.Code ?? "",
                    Validate = StatusClone.Successed,
                    Message = ""
                });
            }
            catch (Exception ex)
            {
                return Ok(new ContentClone()
                {
                    Name = model.Code ?? "",
                    Validate = StatusClone.Error,
                    Message = ex.Message
                });
            }
        }
        [HttpGet]
        public async Task<IActionResult> ImportVODAsync()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ImportVODAsync([FromQuery] string templateStr, [FromBody] B2BModel model,
            [FromServices] IContentStore store, [FromServices] IContentEpisodeStore episodeStore)
        {
            try
            {
                var contentProperties = new Dictionary<string, object>();
                var episodeProperties = new Dictionary<string, object>();
                var jobParameters = new Dictionary<string, object>();
                var partnersStr = model.B2B_Partners;
                var listJobs = new List<Job>();
                var content = (await _contentManager.QueryAsync()).Where(c => model.Code == c.Code).FirstOrDefault();
                if (content == null)
                {
                    return Ok(new ContentClone()
                    {
                        Name = model.Code ?? "",
                        Validate = StatusClone.Error,
                        Message = "Not Found"
                    });
                }
                Guid? templateId = null;
                if (templateStr == "vod")
                {
                    templateId = Options.JobTemplates.VODTemplateId;
                    contentProperties.Add("VOD", true);
                }
                else if (templateStr == "avod")
                {
                    templateId = Options.JobTemplates.AVODTemplateId;
                    if (string.IsNullOrEmpty(partnersStr))
                    {
                        return Ok(new ContentClone()
                        {
                            Name = model.Code ?? "",
                            Validate = StatusClone.Error,
                            Message = "Missing B2B partners"
                        });
                    }
                    var currentPartners = JsonConvert.DeserializeObject<string[]>(content.Episode?.Properties["B2B_Partners"]?.ToString() ?? "");
                    var partners = partnersStr.Split(";");
                    if (currentPartners != null && currentPartners.Length > 0)
                    {
                        partners = partners.Concat(currentPartners).Distinct().ToArray();
                    }
                    episodeProperties.Add("B2B_Partners", partners);
                    episodeProperties.Add("IsB2B", true);
                }
                if (templateId == null)
                {
                    return Ok(new ContentClone()
                    {
                        Name = model.Code ?? "",
                        Validate = StatusClone.Error,
                        Message = "Missing template config"
                    });
                }
                var (templateState, template) = await _templateManager.ReadByIdAsync(templateId.Value);
                if (template != null)
                {
                    var stateE = await episodeStore.UpdatePropertiesAsync(content.Id, episodeProperties);
                    var stateC = await store.UpdatePropertiesAsync(content.Id, contentProperties);
                    if (stateE.Succeeded && stateC.Succeeded)
                    {
                        var (st, value) = await _workflowService.GetByExternalIdAsync(content.Id);
                        jobParameters["$ExternalId"] = content.Id;
                        jobParameters["$WorkflowId"] = value.Id;
                        var job = new Job
                        {
                            JobTemplateId = template.Id,
                            Name = template.Name,
                            Description = $"{content.Code}-{content.Name}",
                            Priority = Priority.Medium,
                            CreatedUser = User.GetName(),
                            JobState = JobState.Empty,
                            JobStatus = JobStatus.New,
                            Parameters = JsonConvert.SerializeObject(jobParameters)
                        };
                        var (sa, result) = await _jobManager.AddAsync(job);
                    }
                }
                return Ok(new ContentClone()
                {
                    Name = model.Code ?? "",
                    Validate = StatusClone.Successed,
                    Message = ""
                });
            }
            catch (Exception ex)
            {
                return Ok(new ContentClone()
                {
                    Name = model.Code ?? "",
                    Validate = StatusClone.Error,
                    Message = ex.Message
                });
            }
        }

        #endregion

        #region Clone Content (Cut File)
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CutFilePreviewAsync([FromBody] CloneCutFileVM model, [FromServices] IContentStore store, [FromServices] IContentEpisodeStore episodeStore)
        {
            try
            {
                var contentProperties = new Dictionary<string, object>();
                var episodeProperties = new Dictionary<string, object>();
                var jobParameters = new Dictionary<string, object>();
                var content = await _contentManager.ReadByIdAsync(model.Id);
                var listJobs = new List<Job>();
                Guid? templateId = null;
                templateId = Options.JobTemplates.CutFileCloneTemplateId;
                contentProperties.Add("CutFileForPreviewAndApprove", true);
                if (templateId == null)
                {
                    return BadRequest("Missing template config");
                }
                if (model.IsCloneContent)
                {
                    var workflowId = model.WorkflowId;
                    var cloneContent = new ContentCreateViewModel()
                    {
                        Name = model.Name ?? content.ViewItem.Name,
                        Code = content.ViewItem.Code,
                        BroadcastDate = content.ViewItem.BroadcastDate,
                        Archived = content.ViewItem.Archived,
                        ContentTypeId = content.ViewItem.ContentTypeId,
                        Description = content.ViewItem.Description,
                        Duration = content.ViewItem.Duration,
                        ProgrammeId = content.ViewItem.ProgrammeId,
                        IsLive = content.ViewItem.IsLive,
                        Status = content.ViewItem.Status,
                        ContentSubjects = content.ViewItem.ContentSubjects,
                        SerializedProperties = content.ViewItem.SerializedProperties,
                        CreatedUser = content.ViewItem.CreatedUser ?? User.GetName(),
                        WorkflowId = workflowId,
                        OUId = content.ViewItem.OUId,
                    };

                    var (state, newContent) = await _contentManager.CreateAsync(cloneContent.ToModel());
                    if (!state.Succeeded)
                    {
                        return BadRequest(state.Message);
                    }
                    if (state.Succeeded && workflowId != Guid.Empty)
                    {
                        var wfState = await _workflowService.WorkflowAttachAsync(newContent.Id, workflowId);
                        var rs = new OperationResult { Message = wfState.Message }.OperationSucceeded();
                        rs.Data = newContent;
                    }
                    content = await _contentManager.ReadByIdAsync(newContent.Id);

                }
                var (templateState, template) = await _templateManager.ReadByIdAsync(templateId.Value);
                if (template != null)
                {
                    var stateE = await episodeStore.UpdatePropertiesAsync(content.ViewItem.Id, episodeProperties);
                    var stateC = await store.UpdatePropertiesAsync(content.ViewItem.Id, contentProperties);
                    if (stateE.Succeeded && stateC.Succeeded)
                    {
                        jobParameters["$ExternalId"] = content.ViewItem.Id;
                        jobParameters["$AssetId"] = model.AssetId;
                        jobParameters["$WorkflowId"] = model.WorkflowId;
                        var job = new Job
                        {
                            JobTemplateId = template.Id,
                            Name = template.Name,
                            Description = $"{content.ViewItem.Code} - {content.ViewItem.Name}",
                            Priority = Priority.Immediate,
                            CreatedUser = User.GetName(),
                            JobState = JobState.Empty,
                            JobStatus = JobStatus.New,
                            Parameters = JsonConvert.SerializeObject(jobParameters)
                        };
                        var (sa, result) = await _jobManager.AddAsync(job);
                    }
                }
                return Ok(new ContentClone() { Name = model.Name ?? "", Validate = StatusClone.Successed, Message = "Cut file preview inprogress" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        public class CloneCutFileVM
        {
            public Guid Id { get; set; }
            public string? Name { get; set; }
            public bool IsCloneContent { get; set; }
            public Guid AssetId { get; set; }
            public Guid WorkflowId { get; set; }
        }

        #endregion

        #region create series
        [Permission(nameof(Create))]
        public async Task<IActionResult> CloneContentAsync(Guid contentId)
        {
            ViewData["PathBase"] = $"{Request.PathBase}";
            var content = new Content();
            try
            {

                var (state, result) = await _contentManager.ReadByIdAsync(contentId);
                if (state.Succeeded)
                {
                    if (result != null)
                    {
                        content = result;

                    }
                }
            }
            catch (Exception ex)
            {
                throw (ex);

            }
            return View(content);
        }
        [Permission(nameof(Create))]
        [HttpPost]
        public async Task<IActionResult> CloneContentAsync(Guid contentId, int episode
        , [FromServices] AssetManager assetManager, [FromServices] IAssetLocatorStore assetLocatorStore, [FromServices] IWorkflowDiagramStore diagramStore)
        {

            var report = new ContentClone();
            try
            {
                var itemForm = new Dictionary<string, Microsoft.Extensions.Primitives.StringValues>();
                var contentData = (await _contentManager.QueryAsync()).Where(c => c.Id == contentId).AsNoTracking().FirstOrDefault();
                var diagram = await diagramStore.GetWorkflowDiagramByExternalIdAsync(contentId);
                var ProgrammeId = contentData?.ProgrammeId ?? Guid.Empty;
                var authorize = await _contentManager.CheckCreatePermission(new Content { ProgrammeId = ProgrammeId });
                authorize.ThrowIfNotSuccess();
                if (contentData != null)
                {

                    var name = contentData.Name;
                    var titleVI = contentData["TitleVI"]?.ToString();
                    var titleVIVOD = contentData.Episode?["TitleVI"]?.ToString();
                    var titleENVOD = contentData.Episode?["TitleEN"]?.ToString();
                    //var pro = JsonConvert.SerializeObject(contentData.Properties) ?? "";
                    var removeProperties = _contentOptionsSnapshot.Value.ContentClone?.RemoveProperties?.ToList() ?? new List<string>();
                    var contentClone = (Content)contentData.Clone();

                    var episodeClone = contentData.Episode != null ? (ContentEpisode)contentData.Episode.Clone() : new ContentEpisode();
                    episodeClone.Id = Guid.Empty;
                    var content = contentClone;
                    content.Id = Guid.Empty;
                    content.Code = null;
                    content.Programme = null;
                    content.CreatedDate = DateTimeOffset.Now;
                    //content.Properties = JsonConvert.DeserializeObject<JObject>(pro) ?? new JObject();
                    var episodeStr = episode.ToString().Length >= 2 ? episode.ToString() : "0" + episode.ToString();
                    if (contentData.Episode != null)
                    {
                        content.Episode = episodeClone;
                    }
                    content.Name = ConvertEpisodeName.RemovePrefix(name, episodeStr);
                    if (titleVI != null)
                    {
                        var title = ConvertEpisodeName.RemovePrefix(titleVI, episodeStr);
                        content["TitleVI"] = title;
                    }
                    if (titleENVOD != null)
                    {
                        var titleVOD = ConvertEpisodeName.RemovePrefix(titleENVOD, episodeStr);
                        content.Episode.TitleEN = titleVOD;
                    }
                    if (titleVIVOD != null)
                    {
                        var titleVOD = ConvertEpisodeName.RemovePrefix(titleVIVOD, episodeStr);
                        content.Episode.TitleVI = titleVOD;
                    }
                    content.SetProperty(episode, "EpisodeNumber");
                    if (removeProperties.Count > 0)
                    {
                        foreach (var item in removeProperties)
                        {
                            if (content.Properties.ContainsKey(item))
                            {
                                content.SetProperty("", item);
                            }
                        }
                    }

                    var (rs, result) = await _contentManager.CreateAsync(content);

                    if (rs.Succeeded)
                    {
                        var x = await _workflowService.WorkflowAttachAsync(result.Id, diagram.Id);
                        var assetTypeIds = Options.ContentClone.AssetTypeIds;
                        var activeAssets = _activeAssetStore.Query().Where(a => assetTypeIds != null && assetTypeIds.Contains(a.AssetTypeId))
                             .Where(a => a.ContentId == contentData.Id).Select(a => a.ActiveAssetId);

                        var assetModels = await _assetStore.Query().Include(a => a.AssetLocator).Where(a => activeAssets.Contains(a.Id)).ToListAsync();
                        var contentIds = new List<Guid> { result.Id };
                        var message = "";
                        if (assetModels != null && assetModels.Count() > 0)
                        {
                            var stateAssets = await _assetStore.CloneAssetInfoAsync(contentIds, assetModels);
                            message = stateAssets.Message;
                        }
                        try
                        {
                            report = new ContentClone()
                            {
                                Id = result.Id,
                                Name = result.Name,
                                Episode = episode,
                                Validate = StatusClone.Successed,
                                Message = "Created content " + (string.IsNullOrEmpty(message) ? "" : "- " + message),

                            };
                        }
                        catch (Exception ex)
                        {
                            report = new ContentClone()
                            {
                                Id = result.Id,
                                Name = result.Name,
                                Episode = episode,
                                Validate = StatusClone.Error,
                                Message = message + " " + ex.Message

                            };
                        }
                    }
                    else
                    {
                        report = new ContentClone()
                        {
                            Id = result.Id,
                            Name = content.Name,
                            Episode = episode,
                            Validate = StatusClone.Error,
                            Message = "Created failed - " + rs.Message,
                        };
                    }

                }
            }
            catch (Exception ex)
            {
                report = new ContentClone()
                {
                    Name = "null",
                    Episode = episode,
                    Validate = StatusClone.Error,
                    Message = ex.Message

                };
            }
            return Json(report);
        }
        public class ContentClone
        {
            public Guid Id { get; set; }
            public string Name { get; set; }
            public int Episode { get; set; }
            public StatusClone Validate { get; set; }
            public string Message { get; set; }
        }
        public enum StatusClone
        {
            Pending,
            Successed,
            Error

        }
        #endregion
        #region clone view for collection and container
        [HttpGet]
        [Permission("Index")]
        public async Task<IActionResult> Index_2Async([FromServices] IChannelManager channelManager,
        [FromServices] IContentStore store,
        Guid? id = null, Guid? channelId = default(Guid?), Guid? contentTypeId = null, Guid? programmeGroupId = null, bool showDetail = true, bool isEmbeded = false)
        {
            ViewBag.Layout = isEmbeded ? "_EmbededLayout" : "_Layout";
            ViewBag.IsEmbeded = isEmbeded;
            ViewBag.ShowDetail = showDetail;
            ViewBag.ContentLogModalView = Options?.ContentUIOptions?.ContentLogModalView ?? false;
            ViewBag.UseFullTextSearch = Options?.UseFulltext;

            ViewBag.AllowExportContentToExcel = Options?.AllowExportContentToExcel;
            ViewBag.ExportContentToExcelUseReportTemplate = Options?.ExportContentToExcelUseReportTemplate;
            ViewBag.ContentExcelTemplate = Options?.ContentUIOptions?.ContentExcelTemplate;
            ViewBag.UserName = User.GetName();
            ViewBag.ChannelId = channelId;
            ViewBag.ContentTypeId = contentTypeId;
            ViewBag.ProgrammeGroupId = programmeGroupId;

            var contentfilterMAM = User.FindFirst(c => c.Type == CoreClaimTypes.ContentFilterMAMClaimType);

            var defaultFilter = ContentFilterProfile.None.IntValue();
            if (contentfilterMAM != null)
            {
                var valurContentFilterMAM = contentfilterMAM?.Value;
                defaultFilter = string.IsNullOrEmpty(valurContentFilterMAM) ? 0 : int.Parse(valurContentFilterMAM);
            }
            else
            {
                if (Options.EnabledDefaultFilterByCensorshipPermission)
                {
                    var checkAuthorizerApprover = await _contentManager.IsApproverAsync(_contentOptionsSnapshot.Value.Workflow.MediaCensorProviders);
                    if (checkAuthorizerApprover)
                    {
                        defaultFilter = ContentFilterProfile.ApprovalPendingByUser.IntValue();
                    }
                }
            }

            ViewBag.Filter = new AdvanceFilterModel()
            {
                FilterProfile = (ContentFilterProfile)defaultFilter
            };

            var channels = channelManager.GetAvailableChannelAsync().OrderBy(a => a.Name).ToList();
            ViewBag.Channels = channels;



            if (Options?.ContentUIOptions?.ContentColumns != null)
            {
                var contentColumns = new List<ContentColumnModel>();
                foreach (var item in Options.ContentUIOptions.ContentColumns)
                {
                    if (item.Value != null)
                    {
                        contentColumns.Add(new ContentColumnModel()
                        {
                            FieldName = item.Value.FieldName ?? item.Key,
                            Locked = item.Value.Locked,
                            Width = item.Value.Width,
                            Formatter = item.Value.Formatter,
                            Title = (string.IsNullOrEmpty(item.Value.Title) ? null : _localizer[item.Value.Title].Value),
                            ContentField = item.Value.ContentField,
                            Hidden = item.Value.Hidden,
                            Order = item.Value.Order,
                            Style = item.Value.Style,
                            Searchable = item.Value.Searchable,
                            MetadataOptions = item.Value.MetadataOptions
                        });
                    }
                }
                ViewBag.ContentColumns = contentColumns.OrderBy(a => a.Order).ToList();
            }
            ViewBag.MaterialForContent = _assetOptionsSnapshot?.Value?.MaterialOptions?.MaterialForContent ?? false;
            ViewBag.StateProviderExistBol = false;
            if (_stateProvider != null)
            {
                ViewBag.StateProviderExistBol = true;
                var materialStatus = await _stateProvider.GetStatesAsync(nameof(AssetMaterialModel.MaterialStatus));
                if (materialStatus != null && materialStatus.Count() > 0)
                {
                    var materialStatusModel = materialStatus.Select(a => new MaterialStatusViewModel(a) { }).ToList();
                    ViewBag.MaterialStatus = materialStatusModel;
                    var contentMaterialAction = _assetOptionsSnapshot?.Value?.MaterialOptions.ContentAction ?? new string[] { };
                    ViewBag.ContentMaterialAction = materialStatus.Where(a => contentMaterialAction.Contains(a.Name)).Select(a => new MaterialStatusViewModel(a) { }).ToList();
                    var materialStatusFilterOption = _assetOptionsSnapshot?.Value?.MaterialOptions?.MaterialStatusFilter;
                    if (materialStatusFilterOption?.Any() ?? false)
                    {
                        ViewBag.MaterialStatusFilter = materialStatusModel.Where(a => materialStatusFilterOption.Contains(a.Name)).ToList();
                    }
                }
            }
            var templateIds = Options?.JobTemplates?.ContentContextMenuTemplateIds ?? new Guid[] { };

            var templates = new List<JobTemplate>();
            var queueJobAuthorization = _resourceAuthorization == null ||
                await _resourceAuthorization.AuthorizeAsync("QueueJobs", ControllerContext);
            if (_templateManager != null && templateIds.Any() && queueJobAuthorization)
            {
                templates = (await _templateManager.QueryAsync()).Where(t => templateIds.Contains(t.Id)).ToList();
            }
            ViewBag.JobTemplates = templates;
            ViewBag.DefaultDownloadAssetType = Options?.AssetTypes?.Final;
            if (id.HasValue)
            {
                var viewModel = new ContentDetailViewModel()
                {
                    Id = id.Value,
                    ContentTypeId = contentTypeId

                };
                if (id != Guid.Empty)
                {
                    var content = store.Query().Where(m => m.Id == id).FirstOrDefault();
                    var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content);
                    ViewBag.IsEditable = content != null
                        && (editAuthorization).Succeeded;

                    ViewBag.AllowReadContent = content != null
                           && (await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Read, content)).Succeeded;

                    ViewBag.IsEditableMessage = editAuthorization.ToString();
                    viewModel.Content = content;
                    if (_contentOptionsSnapshot.Value.DisabledSelectProgrammeGroupInCreate)
                    {
                        try
                        {
                            content.SetProperty(content?.Programme?.ProgrammeGroupId, "ProgrammeGroupId");
                        }
                        catch (Exception)
                        {
                            return View("~/Features/Shared/Views/NotFound.cshtml");
                        }
                    }
                }
                else
                {
                    ViewBag.IsEditable = false;
                    ViewBag.IsEditableMessage = _localizer["Please select a content to edit"];
                }
                try
                {
                    viewModel.UploadTypes = await _uploadTypeProvider.GetUploadTypesAsync(id.Value);
                }
                catch (Exception ex)
                {
                    viewModel.UploadTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }
                try
                {
                    viewModel.IngestTypes = await _uploadTypeProvider.GetIngestTypesAsync(id.Value);
                }
                catch (Exception ex)
                {
                    viewModel.IngestTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }

                return View(viewModel);
            }
            else
            {
                ViewBag.IsEditable = false;
            }

            return View(new ContentDetailViewModel()
            {

                ContentTypeId = contentTypeId

            });

        }

        [HttpGet]
        public async Task<IActionResult> Container_IndexAsync([FromServices] IChannelManager channelManager,
            [FromServices] IContentStore store,
            Guid? id = null, Guid? channelId = default(Guid?), Guid? contentTypeId = null, Guid? programmeGroupId = null, bool showDetail = true, bool isEmbeded = false)
        {
            contentTypeId = contentTypeId ?? Guid.Parse("970f95a4-0a0d-43f4-b22b-04a846c5281d");
            ViewBag.Layout = isEmbeded ? "_EmbededLayout" : "_Layout";
            ViewBag.IsEmbeded = isEmbeded;
            ViewBag.ShowDetail = showDetail || !isEmbeded;
            ViewBag.ContentLogModalView = Options?.ContentUIOptions?.ContentLogModalView ?? false;
            ViewBag.UseFullTextSearch = Options?.UseFulltext;

            ViewBag.AllowExportContentToExcel = Options?.AllowExportContentToExcel;
            ViewBag.ContentExcelTemplate = Options?.ContentUIOptions?.ContentExcelTemplate;
            ViewBag.UserName = User.GetName();
            ViewBag.ChannelId = channelId;
            ViewBag.ContentTypeId = contentTypeId;
            ViewBag.ProgrammeGroupId = programmeGroupId;

            var contentfilterMAM = User.FindFirst(c => c.Type == CoreClaimTypes.ContentFilterMAMClaimType);

            var defaultFilter = ContentFilterProfile.None.IntValue();
            if (contentfilterMAM != null)
            {
                var valurContentFilterMAM = contentfilterMAM?.Value;
                defaultFilter = string.IsNullOrEmpty(valurContentFilterMAM) ? 0 : int.Parse(valurContentFilterMAM);
            }
            else
            {
                if (Options.EnabledDefaultFilterByCensorshipPermission)
                {
                    var checkAuthorizerApprover = await _contentManager.IsApproverAsync(_contentOptionsSnapshot.Value.Workflow.MediaCensorProviders);
                    if (checkAuthorizerApprover)
                    {
                        defaultFilter = ContentFilterProfile.ApprovalPendingByUser.IntValue();
                    }
                }
            }

            ViewBag.Filter = new AdvanceFilterModel()
            {
                FilterProfile = (ContentFilterProfile)defaultFilter
            };

            var channels = channelManager.GetAvailableChannelAsync();
            ViewBag.Channels = channels;



            if (Options?.ContentUIOptions?.ContainerColumns != null)
            {
                var contentColumns = new List<ContentColumnModel>();
                foreach (var item in Options.ContentUIOptions.ContainerColumns)
                {
                    if (item.Value != null)
                    {
                        contentColumns.Add(new ContentColumnModel()
                        {
                            FieldName = item.Value.FieldName ?? item.Key,
                            Locked = item.Value.Locked,
                            Width = item.Value.Width,
                            Formatter = item.Value.Formatter,
                            Title = (string.IsNullOrEmpty(item.Value.Title) ? null : _localizer[item.Value.Title].Value),
                            ContentField = item.Value.ContentField,
                            Hidden = item.Value.Hidden,
                            Order = item.Value.Order,
                            Style = item.Value.Style,
                            Searchable = item.Value.Searchable,
                            MetadataOptions = item.Value.MetadataOptions
                        });
                    }
                }
                ViewBag.ContentColumns = contentColumns.OrderBy(a => a.Order).ToList();
            }
            ViewBag.MaterialForContent = _assetOptionsSnapshot?.Value?.MaterialOptions?.MaterialForContent ?? false;
            ViewBag.StateProviderExistBol = false;
            if (_stateProvider != null)
            {
                ViewBag.StateProviderExistBol = true;
                var materialStatus = await _stateProvider.GetStatesAsync(nameof(AssetMaterialModel.MaterialStatus));
                if (materialStatus != null && materialStatus.Count() > 0)
                {
                    var materialStatusModel = materialStatus.Select(a => new MaterialStatusViewModel(a) { }).ToList();
                    ViewBag.MaterialStatus = materialStatusModel;
                    var contentMaterialAction = _assetOptionsSnapshot?.Value?.MaterialOptions.ContentAction ?? new string[] { };
                    ViewBag.ContentMaterialAction = materialStatus.Where(a => contentMaterialAction.Contains(a.Name)).Select(a => new MaterialStatusViewModel(a) { }).ToList();
                    var materialStatusFilterOption = _assetOptionsSnapshot?.Value?.MaterialOptions?.MaterialStatusFilter;
                    if (materialStatusFilterOption?.Any() ?? false)
                    {
                        ViewBag.MaterialStatusFilter = materialStatusModel.Where(a => materialStatusFilterOption.Contains(a.Name)).ToList();
                    }
                }
            }
            var templateIds = Options?.JobTemplates?.ContentContextMenuTemplateIds ?? new Guid[] { };

            var templates = new List<JobTemplate>();
            var queueJobAuthorization = _resourceAuthorization == null ||
                await _resourceAuthorization.AuthorizeAsync("QueueJobs", ControllerContext);
            if (_templateManager != null && templateIds.Any() && queueJobAuthorization)
            {
                templates = (await _templateManager.QueryAsync()).Where(t => templateIds.Contains(t.Id)).ToList();
            }
            ViewBag.JobTemplates = templates;
            ViewBag.DefaultDownloadAssetType = Options?.AssetTypes?.Final;
            if (id.HasValue)
            {
                var viewModel = new ContentDetailViewModel()
                {
                    Id = id.Value,
                    ContentTypeId = contentTypeId

                };
                if (id != Guid.Empty)
                {
                    var content = (await _contentManager.QueryAsync()).Where(m => m.Id == id).FirstOrDefault();

                    var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content);
                    ViewBag.IsEditable = content != null
                        && (editAuthorization).Succeeded;

                    ViewBag.AllowReadContent = content != null
                           && (await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Read, content)).Succeeded;

                    ViewBag.IsEditableMessage = editAuthorization.ToString();
                    viewModel.Content = content;
                }
                else
                {
                    ViewBag.IsEditable = false;
                    ViewBag.IsEditableMessage = _localizer["Please select a content to edit"];
                }
                try
                {
                    viewModel.UploadTypes = await _uploadTypeProvider.GetUploadTypesAsync(id.Value);
                }
                catch (Exception ex)
                {
                    viewModel.UploadTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }
                try
                {
                    viewModel.IngestTypes = await _uploadTypeProvider.GetIngestTypesAsync(id.Value);
                }
                catch (Exception ex)
                {
                    viewModel.IngestTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }

                return View(viewModel);
            }
            else
            {
                ViewBag.IsEditable = false;
            }

            return View(new ContentDetailViewModel()
            {

                ContentTypeId = contentTypeId

            });

        }
        [HttpGet]
        public async Task<IActionResult> Collection_IndexAsync([FromServices] IChannelManager channelManager,
            [FromServices] IContentStore store,
            Guid? id = null, Guid? channelId = default(Guid?), Guid? contentTypeId = null, Guid? programmeGroupId = null, bool showDetail = true, bool isEmbeded = false)
        {
            contentTypeId = contentTypeId ?? Guid.Parse("1693ffab-1d16-4821-9f89-33b948cc8b6a");
            ViewBag.Layout = isEmbeded ? "_EmbededLayout" : "_Layout";
            ViewBag.IsEmbeded = isEmbeded;
            ViewBag.ShowDetail = showDetail || !isEmbeded;
            ViewBag.ContentLogModalView = Options?.ContentUIOptions?.ContentLogModalView ?? false;
            ViewBag.UseFullTextSearch = Options?.UseFulltext;

            ViewBag.AllowExportContentToExcel = Options?.AllowExportContentToExcel;
            ViewBag.ContentExcelTemplate = Options?.ContentUIOptions?.ContentExcelTemplate;
            ViewBag.UserName = User.GetName();
            ViewBag.ChannelId = channelId;
            ViewBag.ContentTypeId = contentTypeId;
            ViewBag.ProgrammeGroupId = programmeGroupId;

            var contentfilterMAM = User.FindFirst(c => c.Type == CoreClaimTypes.ContentFilterMAMClaimType);

            var defaultFilter = ContentFilterProfile.None.IntValue();
            if (contentfilterMAM != null)
            {
                var valurContentFilterMAM = contentfilterMAM?.Value;
                defaultFilter = string.IsNullOrEmpty(valurContentFilterMAM) ? 0 : int.Parse(valurContentFilterMAM);
            }
            else
            {
                if (Options.EnabledDefaultFilterByCensorshipPermission)
                {
                    var checkAuthorizerApprover = await _contentManager.IsApproverAsync(_contentOptionsSnapshot.Value.Workflow.MediaCensorProviders);
                    if (checkAuthorizerApprover)
                    {
                        defaultFilter = ContentFilterProfile.ApprovalPendingByUser.IntValue();
                    }
                }
            }

            ViewBag.Filter = new AdvanceFilterModel()
            {
                FilterProfile = (ContentFilterProfile)defaultFilter
            };

            var channels = channelManager.GetAvailableChannelAsync();
            ViewBag.Channels = channels;



            if (Options?.ContentUIOptions?.CollectionColumns != null)
            {
                var contentColumns = new List<ContentColumnModel>();
                foreach (var item in Options.ContentUIOptions.CollectionColumns)
                {
                    if (item.Value != null)
                    {
                        contentColumns.Add(new ContentColumnModel()
                        {
                            FieldName = item.Value.FieldName ?? item.Key,
                            Locked = item.Value.Locked,
                            Width = item.Value.Width,
                            Formatter = item.Value.Formatter,
                            Title = (string.IsNullOrEmpty(item.Value.Title) ? null : _localizer[item.Value.Title].Value),
                            ContentField = item.Value.ContentField,
                            Hidden = item.Value.Hidden,
                            Order = item.Value.Order,
                            Style = item.Value.Style,
                            Searchable = item.Value.Searchable,
                            MetadataOptions = item.Value.MetadataOptions
                        });
                    }
                }
                ViewBag.ContentColumns = contentColumns.OrderBy(a => a.Order).ToList();
            }
            ViewBag.MaterialForContent = _assetOptionsSnapshot?.Value?.MaterialOptions?.MaterialForContent ?? false;
            ViewBag.StateProviderExistBol = false;
            if (_stateProvider != null)
            {
                ViewBag.StateProviderExistBol = true;
                var materialStatus = await _stateProvider.GetStatesAsync(nameof(AssetMaterialModel.MaterialStatus));
                if (materialStatus != null && materialStatus.Count() > 0)
                {
                    var materialStatusModel = materialStatus.Select(a => new MaterialStatusViewModel(a) { }).ToList();
                    ViewBag.MaterialStatus = materialStatusModel;
                    var contentMaterialAction = _assetOptionsSnapshot?.Value?.MaterialOptions.ContentAction ?? new string[] { };
                    ViewBag.ContentMaterialAction = materialStatus.Where(a => contentMaterialAction.Contains(a.Name)).Select(a => new MaterialStatusViewModel(a) { }).ToList();
                    var materialStatusFilterOption = _assetOptionsSnapshot?.Value?.MaterialOptions?.MaterialStatusFilter;
                    if (materialStatusFilterOption?.Any() ?? false)
                    {
                        ViewBag.MaterialStatusFilter = materialStatusModel.Where(a => materialStatusFilterOption.Contains(a.Name)).ToList();
                    }
                }
            }
            var templateIds = Options?.JobTemplates?.ContentContextMenuTemplateIds ?? new Guid[] { };

            var templates = new List<JobTemplate>();
            var queueJobAuthorization = _resourceAuthorization == null ||
                await _resourceAuthorization.AuthorizeAsync("QueueJobs", ControllerContext);
            if (_templateManager != null && templateIds.Any() && queueJobAuthorization)
            {
                templates = (await _templateManager.QueryAsync()).Where(t => templateIds.Contains(t.Id)).ToList();
            }
            ViewBag.JobTemplates = templates;
            ViewBag.DefaultDownloadAssetType = Options?.AssetTypes?.Final;
            if (id.HasValue)
            {
                var viewModel = new ContentDetailViewModel()
                {
                    Id = id.Value,
                    ContentTypeId = contentTypeId

                };
                if (id != Guid.Empty)
                {
                    var content = (await _contentManager.QueryAsync()).Where(m => m.Id == id).FirstOrDefault();
                    var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content);
                    ViewBag.IsEditable = content != null
                        && (editAuthorization).Succeeded;

                    ViewBag.AllowReadContent = content != null
                           && (await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Read, content)).Succeeded;

                    ViewBag.IsEditableMessage = editAuthorization.ToString();
                    viewModel.Content = content;
                }
                else
                {
                    ViewBag.IsEditable = false;
                    ViewBag.IsEditableMessage = _localizer["Please select a content to edit"];
                }
                try
                {
                    viewModel.UploadTypes = await _uploadTypeProvider.GetUploadTypesAsync(id.Value);
                }
                catch (Exception ex)
                {
                    viewModel.UploadTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }
                try
                {
                    viewModel.IngestTypes = await _uploadTypeProvider.GetIngestTypesAsync(id.Value);
                }
                catch (Exception ex)
                {
                    viewModel.IngestTypes = new List<IUploadType>();
                    _logger.LogError($"[ContentController][GetIngestTypes] {ex.Message}");
                }

                return View(viewModel);
            }
            else
            {
                ViewBag.IsEditable = false;
            }

            return View(new ContentDetailViewModel()
            {

                ContentTypeId = contentTypeId

            });

        }

        #endregion
        #region change workflow
        [HttpGet]
        public async Task<IActionResult> ChangeWorkflowAsync([FromServices] IChannelManager channelManager,
            [FromServices] IWorkflowDiagramVersionStore diagramVersionStore,
            [FromServices] IWorkflowService workflowService,
            [FromServices] IWorkflowDiagramStore diagramStore, Guid contentId)
        {
            ViewData["PathBase"] = $"{Request.PathBase}";
            try
            {
                ViewBag.ContentId = contentId;
                var (state, content) = await _contentManager.GetByIdAsync(contentId);
                if (string.IsNullOrEmpty(content["ChannelId"]?.ToString()))
                {
                    var pro = (await _programmeManager.QueryAsync()).Include(a => a.ProgrammeChannels).Where(a => a.Id == content.Id).FirstOrDefault();
                    if (pro != null)
                    {
                        content["ChannelId"] = pro.ProgrammeChannels?.FirstOrDefault()?.ChannelId.ToString();
                    }
                }
                var channelId = Guid.Parse(content["ChannelId"]?.ToString() ?? Guid.Empty.ToString());

                var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Include(a => a.ProgrammeChannels).Where(a => a.Disabled == false);

                var channels = new List<SelectListItem>();
                var progammeGroups = new List<SelectListItem>();
                var progammes = new List<SelectListItem>();

                //fill by group
                channels = channelManager.GetAvailableChannelAsync()
                       .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name, Selected = channelId == c.Id ? true : false })
                       .OrderBy(c => c.Text).ToList();

                //group by channel
                var group = await _programmeGroupManager.QueryAsync();

                if (channelId != Guid.Empty && _contentOptionsSnapshot.Value.DisabledSelectProgrammeGroupInCreate)
                {
                    var programmeGroupsId = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId) && p.ProgrammeGroupId != null).Select(p => p.ProgrammeGroupId);
                    group = group.Where(m => programmeGroupsId.Contains(m.Id));

                }
                progammeGroups = group.Select(
                    pg => new SelectListItem
                    {
                        Value = pg.Id.ToString(),
                        Text = pg.Name,
                        Selected = pg.Id == content.Programme.ProgrammeGroupId ? true : false
                    })
                    .ToList();
                //progamme by group
                if (_contentOptionsSnapshot.Value.DisabledSelectProgrammeGroupInCreate)
                {
                    query = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId));
                }
                else
                {
                    if ((content.Programme?.ProgrammeGroupId ?? Guid.Empty) != Guid.Empty)
                    {
                        query = query.Where(p => p.ProgrammeGroupId == content.Programme.ProgrammeGroupId);
                    }
                }

                progammes = query.Select(pg => new SelectListItem { Value = pg.Id.ToString(), Text = pg.Name, Selected = pg.Id == content.ProgrammeId ? true : false }).ToList();
                //workflow
                var wfIds = (await _contentManager.GetWorkflowsWithProgrammeAsync(content.ProgrammeId)).OrderBy(a => a.Name);
                var diagram = await diagramStore.GetWorkflowDiagramByExternalIdAsync(contentId);


                var wfSelectItems = new List<SelectListItem>();
                if (wfIds.Count() > 0)
                {
                    foreach (var temp in wfIds)
                    {
                        if (diagram != null && temp.Id == diagram.Id)
                        {
                            wfSelectItems.Add(new SelectListItem
                            {
                                Value = temp.Id.ToString(),
                                Text = temp.Name,
                                Selected = true
                            });
                        }
                        else
                        {
                            wfSelectItems.Add(new SelectListItem
                            {
                                Value = temp.Id.ToString(),
                                Text = temp.Name
                            });
                        }
                    }
                }

                var (statewf, wf) = await workflowService.GetByExternalIdAsync(contentId);
                var queryVersion = (await diagramVersionStore.GetWorkflowDiagramVersionsAsync(diagram.Id));
                var queryView = queryVersion.Select(v => new DiagrameVersionViewModel()
                {
                    Activated = v.Activated,
                    CreatedDate = v.CreatedDate,
                    CreatedUser = v.CreatedUser,
                    Description = v.Description,
                    Id = v.Id,
                    WorkflowDiagramId = v.WorkflowDiagramId
                }).OrderByDescending(a => a.CreatedDate);
                var dataVersion = queryView.Select(a => new SelectListItem
                {
                    Value = a.Id.ToString(),
                    Text = string.Format("{0}/ {1}", a?.CreatedDateString, a?.CreatedUser) +
              (!string.IsNullOrEmpty(a?.Description) ? string.Format("/ {0}", a.Description) : "") +
              (a.Activated ? string.Format(" ({0})", _localizer["Activated"]) : ""),
                    Selected = a.Id == wf.WorkflowDiagramVersionId
                });
                var editAuthorization = await _resourceAuthorization.AuthorizeAsync(HttpContext.User, ContentOperations.Update, content);
                ViewBag.IsEditable = content != null && editAuthorization.Succeeded;
                return View(new WorkflowChangeViewModel
                {
                    Channels = channels,
                    ProgrammeGroups = progammeGroups,
                    Programmes = progammes,
                    Workflows = wfSelectItems,
                    DiagramVersionId = wf?.WorkflowDiagramVersionId,
                    DiagramVersions = dataVersion,
                }
                );
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }
        [HttpPost]
        public async Task<IActionResult> ChangeWorkflowAsync(Content model,
            [FromServices] IContentLogStore contentLogStore)
        {
            try
            {
                var formData = HttpContext.Request.Form;
                var workflowId = formData["WorkflowWf"].ToString();
                var channelId = formData["ChannelWf"].ToString();
                var diagrameVersionId = formData["DiagramVersionId"].ToString();
                var isChangeVersion = string.IsNullOrEmpty(formData["EnabledChangeVersion"].ToString()) ? false : bool.Parse(formData["EnabledChangeVersion"].ToString());
                var (state, content) = await _contentManager.GetByIdAsync(model.Id);
                if (state.Succeeded && !string.IsNullOrEmpty(workflowId) && content != null)
                {
                    content.ProgrammeId = model.ProgrammeId;
                    if (!string.IsNullOrEmpty(channelId))
                    {
                        content["ChannelId"] = channelId;
                    }
                    var result = await _contentManager.UpdateAsync(content);
                    if (result.Succeeded)
                    {
                        var wfState = await _workflowService.WorkflowChangeAsync(model.Id, isChangeVersion ? Guid.Parse(diagrameVersionId) : Guid.Parse(workflowId));
                        await contentLogStore.AddAsync(new ContentLog
                        {
                            ContentId = model.Id,
                            Name = _localizer["Workflow change"],
                            Description = $"{_localizer[wfState?.State.ToString() ?? "Null state"]} - {wfState?.Message ?? ""}",
                            User = User.GetName(),
                            CreatedDate = DateTimeOffset.Now
                        });
                        return Json(new UpdateContentJsonResult()
                        {
                            Id = content.Id,
                            Succeeded = true,
                            Message = "Update workflow",
                            DebugMessage = "Success"
                        });
                    }
                    else
                    {
                        return Json(new UpdateContentJsonResult()
                        {
                            Succeeded = false,
                            Message = "Can't update content"
                        });
                    }
                }
                return Json(new UpdateContentJsonResult()
                {
                    Succeeded = false,
                    Message = "Can't get content or workflow id"
                });
            }
            catch (Exception ex)
            {
                return Json(new UpdateContentJsonResult()
                {
                    Succeeded = false,
                    Message = ex.Message,
                });
            }
        }
        [HttpGet]
        [Permission("ChangeWorkflow")]
        public async Task<IActionResult> GetVersionsAsync([FromServices] IWorkflowDiagramVersionStore diagramVersionStore,
            Guid workflowId)
        {
            var query = (await diagramVersionStore.GetWorkflowDiagramVersionsAsync(workflowId));
            var queryView = query.Select(v => new DiagrameVersionViewModel()
            {
                Activated = v.Activated,
                CreatedDate = v.CreatedDate,
                CreatedUser = v.CreatedUser,
                Description = v.Description,
                Id = v.Id,
                WorkflowDiagramId = v.WorkflowDiagramId
            }).OrderByDescending(a => a.CreatedDate);
            var data = queryView.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = string.Format("{0}/ {1}", a?.CreatedDateString, a?.CreatedUser) +
              (!string.IsNullOrEmpty(a?.Description) ? string.Format("/ {0}", a.Description) : "") +
              (a.Activated ? string.Format(" ({0})", _localizer["Activated"]) : ""),
                Selected = a.Activated
            });
            return Json(data);
        }
        #endregion change workflow

        #region ingest content
        [HttpGet]
        [Permission("IngestContent")]
        public async Task<IActionResult> IngestContentAsync([FromServices] IChannelManager channelManager)
        {
            ViewData["PathBase"] = $"{Request.PathBase}";
            var channels = new List<ValueOption>();
            channels = channelManager.GetAvailableChannelAsync()
                        .Select(c => new ValueOption { Value = c.Id.ToString(), Text = c.Name })
                        .OrderBy(c => c.Text).ToList();
            return View(channels);
        }

        [HttpPost]
        [Permission("IngestContent")]
        public async Task<IActionResult> CreateContentByIngestAsync(ContentCreateViewModel model, [FromQuery] Guid diagramId)
        {
            try
            {
                var errorMessage = "";
                var date = new DateTimeOffset();
                if (model.BroadcastDate == null)
                {
                    var dateStr = model.Name.Trim().Split(" ").FirstOrDefault();
                    string pattern4 = @"^\d{4}$";
                    string pattern8 = @"^\d{8}$";
                    var check4 = Regex.IsMatch(dateStr ?? "", pattern4);
                    var check8 = Regex.IsMatch(dateStr ?? "", pattern8);
                    if (dateStr != null && check4)
                    {
                        date = DateTimeOffset.ParseExact(dateStr, "ddMM", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        model.BroadcastDate = date;
                    }
                    else if (dateStr != null && check8)
                    {
                        date = DateTimeOffset.ParseExact(dateStr, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None);
                        model.BroadcastDate = date;
                    }
                }
                if (model.BroadcastDate != null)
                {
                    var content = new Content()
                    {
                        Name = model.Name.Trim(),
                        Duration = model.Duration,
                        BroadcastDate = model.BroadcastDate,
                        ProgrammeId = model.ProgrammeId,
                        CreatedUser = _currentUserAccessor.ClaimsPrincipal.GetName(),
                        ContentTypeId = model.ContentTypeId,
                        SerializedProperties = model.SerializedProperties
                    };

                    if (model.ChannelId.HasValue && model.ChannelId.Value != Guid.Empty)
                    {
                        content.SetProperty(model.ChannelId.Value.ToString(), "ChannelId");
                    }

                    if (diagramId != Guid.Empty)
                    {
                        content.SetProperty(diagramId.ToString(), "Workflow");
                    }
                    var (state, rs) = await _contentManager.CreateAsync(content);
                    if (state.Succeeded)
                    {
                        var x = await _workflowService.WorkflowAttachAsync(rs.Id, diagramId);
                        if (x != null)
                        {
                            return Ok(rs);
                        }
                        errorMessage = "Content attach to workflow fail";
                    }
                    else
                    {
                        errorMessage = state?.Message?.ToString() ?? "Unknown error";
                    }
                    //}
                }
                else
                {
                    errorMessage = "BroadcastDate is empty";
                }
                return BadRequest(errorMessage);
            }
            catch (FormatException e)
            {
                return BadRequest("BroadcastDate can't format");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message.ToString());
            }
        }

        [HttpGet]
        [Permission("IngestContent")]
        public async Task<JsonResult> GetAllChannelIngestAsync([FromServices] IChannelManager channelManager)
        {
            try
            {
                var channels = (await channelManager.GetAllAsync()).Where(a => !a.Disabled).OrderBy(a => a.Name);

                return Json(channels);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        [Permission("IngestContent")]
        public async Task<IEnumerable<SelectListItem>> GetAuthorizedProgrammeByGroupIngestAsync(Guid programmeGroupId, Guid? channelId)
        {
            try
            {
                var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false && a.ProgrammeGroupId == programmeGroupId);
                if (channelId.HasValue)
                {
                    query = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId.Value));
                }

                var prSelectItems = new List<SelectListItem>();
                if (query.Count() > 0)
                {
                    foreach (var temp in query)
                    {
                        prSelectItems.Add(new SelectListItem
                        {
                            Value = temp.Id.ToString(),
                            Text = temp.Name
                        });
                    }
                }
                return prSelectItems;
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission("IngestContent")]
        public async Task<JsonResult> GetAllProgrammeIngestAsync(Guid? channelId, Guid? programmeGroupId)
        {
            var query = (await _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.Read)).Where(a => a.Disabled == false);
            if (channelId.HasValue)
            {
                query = query.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId.Value));
            }
            if (programmeGroupId.HasValue)
            {
                query = query.Where(p => p.ProgrammeGroupId == programmeGroupId.Value);
            }
            var result = query.OrderBy(a => a.Name);

            return Json(result);
        }

        [HttpPost]
        [Permission("IngestContent")]
        public async Task<IActionResult> GenerateCodeIngestAsync(Guid programmeId)
        {
            var code = await _contentManager.GenerateCodeAsync(programmeId);
            return Content(code);
        }

        [HttpPost]
        [Permission("IngestContent")]
        public async Task<IActionResult> GetProgrammeIngestAsync(Guid programmeId)
        {
            var prog = (await _programmeManager.GetByIdAsync(programmeId)).EditItem;
            return Json(prog ?? new Programme());
        }

        [HttpGet]
        [Permission("IngestContent")]
        public async Task<bool> CheckContentNameExistIngestAsync(string name, Guid programmeId, Guid? contentId)
        {
            var _checkOption = Options?.SecurityOptions?.CheckDuplicateContentName;
            if (string.IsNullOrEmpty(_checkOption))
            {
                return true;
            }
            var exist = (await _contentManager.QueryAsync())
                    .FirstOrDefault(
                        a => (_checkOption.Equals("Programme"))
                            ? (a.ProgrammeId == programmeId && a.Name.Equals(name) && a.Status != MediaStatus.Removed)
                            : (a.Name.Equals(name) && a.Status != MediaStatus.Removed)
                    );
            if ((exist != null && !contentId.HasValue) || (exist != null && contentId.HasValue && exist.Id != contentId))
            {
                return false;
            }
            return true;
        }

        [HttpPost]
        [Permission("IngestContent")]
        public async Task<IActionResult> CreateMetadataIngestAsync(Guid? id,
            Content model,
            [FromServices] IMetadataProvider metadataProvider)
        {
            try
            {
                var start = DateTime.Now;
                var formData = HttpContext.Request.Form;
                var contentCode = formData["Code"].FirstOrDefault();

                if (contentCode == null)
                {
                    throw new Exception("Code is empty!");
                }
                Guid.TryParse(formData["ProgrammeId"], out var ProgrammeId);
                var authorize = await _contentManager.CheckCreatePermission(new Content { ProgrammeId = ProgrammeId });
                authorize.ThrowIfNotSuccess();

                try
                {
                    var metadataName = Options.ContentTypes.DicValue?.FirstOrDefault(x => x.Value.Id == model.ContentTypeId).Key ?? "MAM.Content";

                    _logger.LogWarning("model" + JsonConvert.SerializeObject(model));
                    _logger.LogWarning("formData" + JsonConvert.SerializeObject(formData));
                    var item = await metadataProvider.SaveAsync<Content, Guid>(metadataName, model, formData, ComponentModel.FormMode.Create);

                    return Json(new UpdateContentJsonResult()
                    {
                        Id = item.Id,
                        Succeeded = true,
                        Message = "Created",
                        DebugMessage = "Success"
                    });
                }
                catch (Exception ex)
                {
                    return Json(new UpdateContentJsonResult()
                    {
                        Succeeded = false,
                        Message = ex.Message,
                        DebugMessage = ex.Message,
                    });
                }
            }
            catch (Exception ex)
            {
                return Json(new UpdateContentJsonResult()
                {
                    Succeeded = false,
                    Message = ex.Message,
                });
            }
        }
        #endregion ingest content

        #region export sensitive
        [HttpGet]
        [Permission("PreviewAndApprove")]
        public async Task<IActionResult> ExportSensitiveAsync()
        {
            return View();
        }

        [HttpGet]
        [Permission("PreviewAndApprove")]
        public async Task<IActionResult> ExportSensitiveDataAsync([DataSourceRequest] DataSourceRequest request, [FromServices] ISceneStore sceneStore, DateTime startDate, DateTime endDate)
        {
            var scenes = sceneStore.GetSensitiveScenes()
                .Where(m => m.SensitiveObjectPosition != null
                && m.SensitiveObjectPosition.CreatedAt.Date >= startDate.Date
                && m.SensitiveObjectPosition.CreatedAt.Date <= endDate.Date);

            if (scenes.Any())
            {
                var sceneModels = scenes.Select(m => new { m.AssetId, m.SceneType, m.StartOffset, m.Duration, m.SensitiveObjectPosition.XCenterCoordinates, m.SensitiveObjectPosition.YCenterCoordinates });
                var assetIds = scenes.Select(m => m.AssetId).Distinct().ToList();
                var assets = _assetStore.Query()
                    .Where(m => assetIds.Contains(m.Id))
                    .Select(m => new { m.Id, m.ContentId, m.Name })
                    .ToList();

                var contentIds = assets.Select(m => m.ContentId).Distinct().ToList();
                var contents = (await _contentManager.QueryAsync())
                    .Where(m => contentIds.Contains(m.Id))
                    .Select(m => new { m.Id, m.Name, m.Code })
                    .ToList();

                var data =
                    from c in contents
                    join ast in assets on c.Id equals ast.ContentId into temp
                    from e in temp.DefaultIfEmpty()
                    join s in sceneModels on e.Id equals s.AssetId into temp2
                    from p in temp2.DefaultIfEmpty()
                    group new
                    {
                        ContentId = c.Id,
                        ContentName = c.Name,
                        ContentCode = c.Code,
                        AssetId = e?.Id,
                        SceneType = p?.SceneType,
                        StartOffset = p?.StartOffset,
                        Duration = p?.Duration,
                        XCenterCoordinates = p?.XCenterCoordinates,
                        YCenterCoordinates = p?.YCenterCoordinates
                    } by c.Id into grouped
                    select new SensitiveDataExport
                    {
                        ContentId = grouped.Key,
                        ContentName = grouped.FirstOrDefault()?.ContentName,
                        ContentCode = grouped.FirstOrDefault()?.ContentCode,
                        SensitiveObjects = grouped.Select(g => new SensitiveObject
                        {
                            AssetId = g.AssetId,
                            SceneType = g.SceneType,
                            StartOffset = g.StartOffset,
                            Duration = g.Duration,
                            XCenterCoordinates = g.XCenterCoordinates,
                            YCenterCoordinates = g.YCenterCoordinates
                        }).ToList()
                    };
                var result = data.ToDataSourceResult(request);
                return Json(result);
            }

            return Json(new List<object>());


        }
        #endregion


    }
}
