using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Xml.Linq;
using HD;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Models;
using HD.Station.Notification.Assets;
using HD.Station.Security;
using HD.Station.Security.Data;
using HD.Workflow;
using HD.Workflow.Data;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace HD.Station.Contents.Manager
{
    public class ContentsManager : ManagerBase<Content, Guid>, IContentsManager
    {
        private ICurrentUserAccessor<Users> _currentUserAccessor;
        private IContentActiveAssetStore _contentActiveAssetStore;
        private IMediaAssetService _mediaAssetService;
        private IAssetStore _assetStore;
        private ContentOptions _options;
        public ContentOptions Options => _options;
        private IProgrammeWorkflowStore _programmeWorkflowStore;
        private IWorkflowDiagramStore _workflowDiagramStore;
        private IWorkflowStore _workflowStore;
        private IProgrammeStore _programmeStore;
        private IAssetTypeStore _assetTypeStore;
        private IContentStore _contentStore;
        private IMemoryCache _memCache;
        private ISecurityGroupStore<Groups, Users, Roles> _securityGroupStore;
        private IUserStore _userStore;

        private IContentRunLogsStore _contentRunLogsStore;
        private IHistoryDownloadStore _historyDownloadStore;

        public INotificationService NotificationService { get; set; }
        ILogger _logger;

        public ClaimsPrincipal User => _currentUserAccessor.ClaimsPrincipal;

        private IDistributedCache _distributedCache;

        public ContentsManager(ICurrentUserAccessor<Users> currentUserAccessor,
            IContentActiveAssetStore contentActiveAssetStore,
            IMediaAssetService mediaAssetService,
            IAssetStore assetStore,
            IOptions<ContentOptions> options,
            IServiceProvider serviceProvider, IContentStore contentRepository,
            IProgrammeWorkflowStore programmeWorkflowStore,
            IProgrammeStore programmeStore,
            IAssetTypeStore assetTypeStore,
            IContentRunLogsStore contentRunLogsStore,
            IMemoryCache memCache,
            IHistoryDownloadStore historyDownloadStore
            , ILogger<ContentsManager> logger
            , IUserStore userStore
            , IDistributedCache distributedCache
            ) : base(serviceProvider, contentRepository)
        {
            _currentUserAccessor = currentUserAccessor;
            _contentActiveAssetStore = contentActiveAssetStore;
            _mediaAssetService = mediaAssetService;
            _assetStore = assetStore;
            _options = options.Value;
            _programmeWorkflowStore = programmeWorkflowStore;
            _workflowDiagramStore = serviceProvider.GetService<IWorkflowDiagramStore>();
            _workflowStore = serviceProvider.GetService<IWorkflowStore>();
            _programmeStore = programmeStore;
            _assetTypeStore = assetTypeStore;
            _contentStore = contentRepository;
            _memCache = memCache;
            _securityGroupStore = serviceProvider.GetService<ISecurityGroupStore<Groups, Users, Roles>>();
            _contentRunLogsStore = contentRunLogsStore;
            _historyDownloadStore = historyDownloadStore;
            NotificationService = serviceProvider.GetService<INotificationService>();
            _logger = logger;
            _userStore = userStore;
            _distributedCache = distributedCache;
        }

        public async Task<IQueryable<Content>> GetContentsOfUsAsync()
        {
            return (await QueryAsync()).Where(a => a.Status != MediaStatus.Removed && a.Status != MediaStatus.Purged);
        }
        #region CRUD
        public async Task<IQueryable<Content>> GetAllAsync()
        {
            return (await QueryAsync()).Where(a => a.Status != MediaStatus.Removed && a.Status != MediaStatus.Purged);
        }
        public async Task<(OperationResult State, Content Value)> GetAsync(Guid id)
        {
            return await base.GetByIdAsync(id, ContentOperations.Read);
        }

        public override Task<(OperationResult State, Content EditItem)> GetByIdAsync(Guid id, OperationAuthorizationRequirement requirement = null)
        {
            requirement = requirement != null ? new ContentOperationAuthorizationRequirement { Name = requirement.Name } : ContentOperations.Read;
            return base.GetByIdAsync(id, requirement);
        }

        public async Task<OperationResult> PreCreateCheckAsync(Content content)
        {
            var _checkOption = _options?.SecurityOptions?.CheckDuplicateContentName;
            var _checkRemoved = _options?.SecurityOptions?.CheckDuplicateWithRemovedContent ?? true;
            var removedStatus = new MediaStatus[] { MediaStatus.Purged, MediaStatus.Removed };
            if (!string.IsNullOrEmpty(_checkOption))
            {
                var contentName = content.Name.Trim();
                var contentExist = _contentStore.Query().Where(
                    a => ((_checkOption.Equals("Programme")) ? (a.Name == contentName && a.ProgrammeId == content.ProgrammeId) : (a.Name == contentName))
                    && (_checkRemoved || !removedStatus.Contains(a.Status))
                ).Any();
                if (contentExist)
                {
                    return OperationResult.Failed(new Exception("Content name already exists!"), "Content name already exists!");
                }
            }
            return OperationResult.Success;
        }

        public async Task<(OperationResult State, Content Value)> CreateAsync(Content content, ContentCreateOptions options)
        {
            try
            {
                // check name exist
                var check = await PreCreateCheckAsync(content);
                if (!check.Succeeded)
                {
                    return (check, null);
                }
                content.CreatedDate = DateTime.Now;
                if (content.BroadcastDate == null)
                {
                    content.BroadcastDate = content.CreatedDate.AddDays(1);
                }
                content.ModifiedUser = _currentUserAccessor.ClaimsPrincipal.GetName();
                content.CreatedUser = content.CreatedUser ?? (_currentUserAccessor.ClaimsPrincipal.Identity.IsAuthenticated ? _currentUserAccessor.ClaimsPrincipal.GetName() : content.CreatedUser);

                // check if OU not found or disabled
                if (content.OUId.HasValue && content.OUId.Value != Guid.Empty && _securityGroupStore != null)
                {
                    var ou = await _securityGroupStore.GetByIdAsync(content.OUId.Value);
                    if (ou == null || ou.Disabled)
                    {
                        content.OUId = null;
                    }
                }

                // if OU is null, set OU = content.CreatedUser's OU
                if (!content.OUId.HasValue || content.OUId.Value == Guid.Empty)
                {
                    var orgUnit = await GetManagedOUIdAsync(content.CreatedUser);
                    if (!string.IsNullOrEmpty(orgUnit) && Guid.TryParse(orgUnit, out Guid OrgUnitId))
                    {
                        content.OUId = OrgUnitId;
                    }
                }

                var authorized = await AuthorizeAsync(content, ContentOperations.Create);
                if (!authorized.Succeeded)
                {
                    return (authorized, null);
                }

                var (state, model) = await _contentStore.AddAsync(content, options);

                return (state, model);
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }

        public override Task<(OperationResult State, Content EditItem)> AddAsync(Content model)
            => throw new NotImplementedException("Use CreateAsync instead");

        private async Task<string> GetManagedOUIdAsync(string user)
        {
            if (string.IsNullOrEmpty(user))
            {
                return null;
            }
            if (_currentUserAccessor.ClaimsPrincipal.Identity.IsAuthenticated
                && string.Equals(user, _currentUserAccessor.ClaimsPrincipal.GetName(), StringComparison.OrdinalIgnoreCase))
            {
                return _currentUserAccessor.ClaimsPrincipal.GetManagedOUId();
            }
            var us = await _userStore.FindAsync(u => u.UserName == user);
            if (us != null && _securityGroupStore != null)
            {
                var managedOU = await _securityGroupStore.GetMainGroupAsync(us);
                if (managedOU.Value != null)
                {
                    return managedOU.Value.Id.ToString();
                }
            }
            return null;
        }

        public override async Task<OperationResult> UpdateAsync(Content content)
        {
            // check name exist
            var _checkOption = _options?.SecurityOptions?.CheckDuplicateContentName;
            if (!string.IsNullOrEmpty(_checkOption))
            {
                var contentExist = await _contentStore.FindAsync(
                    a => (_checkOption.Equals("Programme")) ? (a.Name == content.Name && a.ProgrammeId == content.ProgrammeId && a.Id != content.Id) : (a.Name == content.Name && a.Id != content.Id)
                );
                if (contentExist != null)
                {
                    return OperationResult.Failed(new Exception("Content name already exists!"), "Content name already exists!");
                }
            }
            content.ModifiedUser = _currentUserAccessor.ClaimsPrincipal.GetName();
            var authorized = await AuthorizeAsync(content, ContentOperations.Update);
            if (!authorized.Succeeded)
            {
                return authorized;
            }
            var props = content.Properties;
            var properties = content.ChangedProperties.ToDictionary(p => p, p => props[p].ToObject<object>());

            //var origins = new Dictionary<string, object?>();
            Dictionary<string, object?> currents = new Dictionary<string, object?>();
            var originContent = await _contentStore.Query().Where(a => a.Id == content.Id).AsNoTracking().FirstOrDefaultAsync();
            if (originContent != null)
            {
                var nameofInEntity = typeof(Entity).GetProperties().Select(a => a.Name).ToList();
                foreach (PropertyInfo prop in content.GetType().GetProperties().Where(a => !nameofInEntity.Contains(a.Name)))
                {
                    string propName = prop.Name;
                    var val = content.GetType().GetProperty(propName).GetValue(content, null);
                    var originVal = originContent.GetType().GetProperty(propName).GetValue(originContent, null);
                    if (val?.ToString() != originVal?.ToString())
                    {
                        currents[propName] = val;
                    }
                }
            }

            var state = await _contentStore.UpdateAsync(content);

            if (state.Succeeded)
            {
                if (content.ChangedProperties.Any() || currents.Any())
                {
                    await NotificationService.NoticeAsync(content, new ContentChangeEvent() { Name = "PropertiesModified", ContentId = content.Id, ChangedProperties = properties, ChangedFields = currents });
                }
            }
            return state;
        }
        public async Task<OperationResult> DeleteAsync(Guid id)
        {
            //var approved = await IsContentApprovedAsync(id);
            //if (approved) {
            //    return OperationResult.Failed(null, "Content was approved");
            //}
            var (state, content) = await GetByIdAsync(id, ContentOperations.Delete);
            if (!state.Succeeded)
            {
                return state;
            }

            content.Status = MediaStatus.Removed;
            content.RemovedDate = DateTimeOffset.Now;
            content.RemovedUser = _currentUserAccessor.ClaimsPrincipal.GetName();
            var result = await _contentStore.UpdateAsync(content);
            if (result.Succeeded)
            {
                var changedFields = new Dictionary<string, object?>();
                changedFields.Add(nameof(Content.Status), MediaStatus.Removed.StringValue());
                await NotificationService.NoticeAsync(content, new ContentChangeEvent() { Name = "Removed", ContentId = content.Id, ChangedFields = changedFields, ChangedProperties = new Dictionary<string, object?>() });
            }
            return result;
        }

        public override async Task<(OperationResult State, Content ViewItem)> DeletePreCheckAsync(Guid id)
        {
            if (id == Guid.Empty)
            {
                return (OperationResult.Failed(null, "Please select a content"), null);
            }
            var (state, content) = await GetByIdAsync(id, ContentOperations.Delete);
            if (!state.Succeeded)
            {
                return (state, content);
            }
            if (content == null)
            {
                return (OperationResult.Failed(null, "Content not found"), null);
            }
            var approved = await IsContentApprovedAsync(id);
            if (approved)
            {
                var authState = await AuthorizeAsync(content, ContentOperations.AdminDelete);
                if (authState.Succeeded)
                {
                    return (new OperationResult { Message = "Content was approved" }.OperationSucceeded(), content);
                }
                else
                {
                    return (OperationResult.Failed(null, "Content was approved"), content);
                }
            }
            return (state, content);
        }

        public async Task<string> GenerateCodeAsync(Guid programmeId)
        {
            var ouId = _currentUserAccessor?.ClaimsPrincipal?.GetManagedOUId();

            if (Guid.TryParse(ouId, out Guid organizationalUnitId))
            {
                return await _contentStore.GetCodeByProgrammeAsync(programmeId, organizationalUnitId);
            }
            else
            {
                return await _contentStore.GetCodeByProgrammeAsync(programmeId, null);
            }
        }

        public Task<OperationResult> CheckCreatePermission(Content content)
        {
            return AuthorizeAsync(content, ContentOperations.Create);
        }
        public async override Task<IQueryable<Content>> QueryAsync(string filterText = null, bool includeDisabled = false)
        {
            var query = await (_contentStore.Query().Where(c => string.IsNullOrEmpty(filterText) || c.Name.Contains(filterText) || c.Code.Contains(filterText) || c.Description.Contains(filterText))
                .AuthorizeAsync(ResourceAuthorization, ContentOperations.List));

            return query;
        }
        #endregion

        #region ContentFilter
        public async Task<IQueryable<Content>> GetContentsOfCurrentUserAsync()
        {
            return (await GetAllAsync()).Where(a => a.CreatedUser == _currentUserAccessor.ClaimsPrincipal.GetName());
        }

        // danger
        //public async Task<IQueryable<Content>> GetContentsHasFileAsync() {
        //    var lstContentId = _contentActiveAssetStore.Query().Select(a => a.ContentId).ToList();
        //    return (await GetAllAsync()).Where(a => lstContentId.Contains(a.Id));
        //}

        public bool CheckContentHasFile(Guid contentId)
        {
            return _contentActiveAssetStore.Query().Any(a => a.ContentId == contentId);
        }

        public async Task<IQueryable<Content>> GetContentsWithoutFileAsync()
        {
            var lstContentId = _contentActiveAssetStore.Query().Select(a => a.ContentId).ToList();
            return (await GetAllAsync()).Where(a => !lstContentId.Contains(a.Id));
        }
        public async Task<List<string>> GetPreviewUrlsByContentIdAsync(Guid contentId)
        {
            var contentActiveAsset = _contentActiveAssetStore.Query().Where(a => a.ContentId == contentId).FirstOrDefault();
            return await _mediaAssetService.LstPreviewUrlAsync(contentActiveAsset.ActiveAssetId);
        }
        public async Task<List<string>> GetUrlsByContentAndTypeAsync(Guid contentId, Guid assetTypeId, Guid? accessZoneId = null)
        {
            var result = new List<string>();
            try
            {
                var assetIds = _assetStore.Query().Where(a => a.ContentId == contentId && a.AssetTypeId == assetTypeId).Select(a => a.Id).ToList();
                foreach (var temp in assetIds)
                {
                    result.AddRange(await _mediaAssetService.LstUncPathAsync(temp));
                }
            }
            catch { throw; }
            return result;
        }
        public async Task<List<AssetViewModel>> GetProductionsByContentIdAsync(Guid contentId, Guid? accessZoneId = null)
        {
            var result = new List<AssetViewModel>();
            var assetTypes = _options.AssetTypes.Production ?? new Guid[] { };
            var assets = (await _mediaAssetService.GetLstActivatedAssetAsync(contentId)).Where(a => assetTypes.Contains((Guid)a.AssetTypeId));

            foreach (var asset in assets)
            {
                var mediaAsset = await _mediaAssetService.GetMediaAssetAsync(asset.Id);
                var assetType = await _assetTypeStore.GetByIdAsync((Guid)asset.AssetTypeId);
                var uncPaths = await _mediaAssetService.LstUncPathAsync(asset.Id, accessZoneId);
                result.Add(new AssetViewModel
                {
                    AssetId = asset.Id,
                    AssetTypeId = (Guid)asset.AssetTypeId,
                    AssetTypeName = assetType?.Name,
                    ContentId = contentId,
                    Name = asset.Name,
                    Duration = mediaAsset?.Duration,
                    Timecode = mediaAsset?.Timecode,
                    MarkIn = mediaAsset?.MarkIn,
                    MarkOut = mediaAsset?.MarkOut,
                    FramerateDemoniator = mediaAsset?.FramerateDemoniator,
                    FramerateNumerator = mediaAsset?.FramerateNumerator,
                    UncPaths = uncPaths.ToList(),
                    IsActive = true
                });
            }

            return result;
        }

        public async Task<List<AssetViewModel>> GetBroadcastsByContentIdAsync(Guid contentId, Guid? accessZoneId = null)
        {
            var result = new List<AssetViewModel>();
            var assetTypes = _options.AssetTypes.Broadcast ?? new Guid[] { };

            var (count, assets) = await _mediaAssetService.FindAllWithLocationAsync(a => a.ContentId == contentId && assetTypes.Contains(a.AssetTypeId.Value), accessZoneId);

            var activated = (await _mediaAssetService.GetLstActivatedAssetAsync(contentId)).Where(a => assetTypes.Contains((Guid)a.AssetTypeId));

            foreach (var asset in assets)
            {
                var mediaAsset = await _mediaAssetService.GetMediaAssetAsync(asset.Id);
                var assetType = await _assetTypeStore.GetByIdAsync((Guid)asset.AssetTypeId);
                var uncPaths = await _mediaAssetService.LstUncPathAsync(asset.Id, accessZoneId);
                result.Add(new AssetViewModel
                {
                    AssetId = asset.Id,
                    AssetTypeId = (Guid)asset.AssetTypeId,
                    AssetTypeName = assetType?.Name,
                    ContentId = contentId,
                    Name = asset.Name,
                    Duration = mediaAsset?.Duration,
                    Timecode = mediaAsset?.Timecode,
                    MarkIn = mediaAsset?.MarkIn,
                    MarkOut = mediaAsset?.MarkOut,
                    FramerateDemoniator = mediaAsset?.FramerateDemoniator,
                    FramerateNumerator = mediaAsset?.FramerateNumerator,
                    UncPaths = uncPaths.ToList(),
                    IsActive = activated.Any(a => a.Id == asset.Id)
                });
            }

            return result;
        }

        public async Task<IQueryable<Content>> GetContentsHasDeletedRequestAsync()
        {
            return (await base.QueryAsync()).Where(a => a.Status == MediaStatus.Removed);
        }
        public async Task<IQueryable<Content>> GetContentsHasLowresAsync()
        {
            var lstAssetId = _assetStore.Query()
                .Where(a => a.ReferenceAssetId != null
                && (a.AssetTypeId.Value == _options.AssetTypes.Web || (a.ReferenceType.HasValue && a.ReferenceType.Value == ReferenceType.Web)))
                .Select(a => a.ReferenceAssetId)
                .ToList();
            var lstContentId = _contentActiveAssetStore.Query()
                .Where(a => lstAssetId.Contains(a.ActiveAssetId))
                .Select(a => a.ContentId).ToList();
            return (await GetAllAsync()).Where(a => lstContentId.Contains(a.Id));
        }
        #endregion

        #region Content Extensions
        public async Task<IEnumerable<WorkflowDiagram>> GetWorkflowsWithProgrammeAsync(Guid? programmeId, ExternalType externalType = ExternalType.Content)
        {
            if (_workflowDiagramStore == null)
            {
                throw new InvalidOperationException("Unable to resolve for type IWorkflowDiagram");
            }
            if (!programmeId.HasValue)
            {
                return null;
            }
            var wfIds = _programmeWorkflowStore.Query()
                .Where(c => c.ProgrammeId == programmeId)
                .Select(a => a.WorkflowDiagramId)
                .ToList(); // need ToList because different DbContext

            var wfquery = _workflowDiagramStore.Query().Where(d => wfIds.Contains(d.Id) && !d.Disabled && d.ExternalType == externalType).OrderBy(w => w.Name);
            return await _workflowDiagramStore.GetResultAsync(wfquery);

        }

        public async Task<IEnumerable<Programme>> GetProgrammesWithWorkflowAsync(Guid? workflowId)
        {
            try
            {
                if (!workflowId.HasValue)
                {
                    return null;
                }
                var wfIds = _programmeWorkflowStore.Query()
                    .Where(c => c.WorkflowDiagramId == workflowId)
                    .Select(a => a.ProgrammeId);
                var wfquery = _programmeStore.Query().Where(d => wfIds.Contains(d.Id) && !d.Disabled).OrderBy(w => w.Name);
                return await _programmeStore.GetResultAsync(wfquery);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<Activity> GetActivitiesIdFromProviders(Guid[] providers)
        {
            return _memCache.GetOrCreate(Tuple.Create("ActivitiesByProvider", providers), ActivitiesByProviderFactory).ToList();

        }

        public List<Activity> GetActivitiesIdFromProvidersString(string providersString)
            => GetActivitiesIdFromProviders(providersString.Split(new char[] { ',', ';' })
                .Select(id => Guid.Parse(id)).ToArray());

        private IEnumerable<Activity> ActivitiesByProviderFactory(ICacheEntry entry)
        {
            var ids = ((Tuple<string, Guid[]>)entry.Key).Item2;
            return _contentStore.GetActivitiesByProviderAsync(ids).GetAwaiter().GetResult();
        }
        #endregion
        public async Task<IQueryable<Content>> GetQueryByFilterProfileAsync(ContentFilterProfile filterProfile, FilterModel filterModel = null, string materialStatus = null, Guid[] assetTypeIds = null, params Guid[] providers)
        {
            IQueryable<Content> contents
                = (filterModel != null && !string.IsNullOrEmpty(filterModel.SearchText)) ? await _contentStore.FilterByTextAsync(filterModel, materialStatus) : await _contentStore.QueryWithMaterialStatusAsync(materialStatus);

            if (filterProfile != ContentFilterProfile.ApprovalPendingByUser && User.Identity.IsAuthenticated)
            {
                contents = await contents.AuthorizeAsync(ResourceAuthorization, ContentOperations.Read);
            }

            if (filterProfile != ContentFilterProfile.DeletePending)
            {
                contents = contents.Where(c => c.Status != MediaStatus.Removed && c.Status != MediaStatus.Purged);
            }
            switch (filterProfile)
            {
                case ContentFilterProfile.HasFiles:
                    var assetTypes = new List<Guid>();

                    if (assetTypeIds != null && assetTypeIds.Any())
                    {
                        assetTypes.AddRange(assetTypeIds);
                    }
                    else
                    {
                        assetTypes.AddRange(_options.AssetTypes.Production ?? new Guid[] { });
                        assetTypes.AddRange(_options.AssetTypes.Broadcast ?? new Guid[] { });
                        assetTypes.AddRange(_options.AssetTypes.Temporary ?? new Guid[] { });
                        assetTypes.AddRange(_options.AssetTypes.Distribution ?? new Guid[] { });
                        assetTypes.Add(_options.AssetTypes.Docs);
                    }


                    contents = _contentStore.FilterByAssetType(contents, assetTypes.Where(t => t != Guid.Empty).Distinct().ToArray(), null);
                    break;
                case ContentFilterProfile.HasWebFile:
                    contents = _contentStore.FilterByAssetType(contents, new Guid[] { _options.AssetTypes.Web });
                    break;
                case ContentFilterProfile.NoFile:
                    contents = _contentStore.FilterNonAsset(contents);
                    break;
                case ContentFilterProfile.MyContent:
                    contents = _contentStore.FilterByAuthor(contents, _currentUserAccessor.ClaimsPrincipal.GetName());
                    break;
                case ContentFilterProfile.ApprovalPending:
                    var activities = GetActivitiesIdFromProviders(providers);
                    contents = _contentStore.FilterByApproval(contents, activities.Select(a => a.Id).ToList(), new ApprovalStatus[] { ApprovalStatus.Pending });
                    break;
                case ContentFilterProfile.ApprovalPendingByUser:
                    activities = GetActivitiesIdFromProviders(providers);
                    var activityProgrammes = this.GetActivityProgrammes(activities);
                    var activityGroups = this.GetActivityGroups(activities);
                    contents = _contentStore.FilterByApproval(contents, activityProgrammes, activityGroups, new ApprovalStatus[] { ApprovalStatus.Pending }, null);
                    break;
                case ContentFilterProfile.UploadPending:
                    var activities2 = new List<Activity>();
                    var uploadActivities = _options?.Workflow?.UploadActivities;
                    if (uploadActivities != null && uploadActivities.Length > 0)
                    {
                        activities2 = uploadActivities.ToList();
                    }
                    else
                    {
                        activities2 = GetActivitiesIdFromProviders(_options.Workflow.UploadProviders);
                    }
                    contents = _contentStore.FilterByActivity(contents, activities2.Select(a => a.Id).ToList(), new TaskState[] { TaskState.Pending });
                    foreach (var requirement in activities2.Select(a => new WorkflowAuthorizationRequirement { Name = a.Key }))
                    {
                        contents = await contents.AuthorizeAsync(ResourceAuthorization, requirement);
                    }
                    break;
                case ContentFilterProfile.Approved:
                    var activities3 = GetActivitiesIdFromProviders(providers);
                    contents = _contentStore.FilterByApproval(contents, activities3.Select(a => a.Id).ToList(), new ApprovalStatus[] { ApprovalStatus.Accepted, ApprovalStatus.Rejected }, _currentUserAccessor.ClaimsPrincipal.GetName());
                    break;
                case ContentFilterProfile.Accepted:
                    var activities4 = GetActivitiesIdFromProviders(providers);
                    contents = _contentStore.FilterByApproval(contents, activities4.Select(a => a.Id).ToList(), new ApprovalStatus[] { ApprovalStatus.Accepted }, _currentUserAccessor.ClaimsPrincipal.GetName());
                    break;
                case ContentFilterProfile.Rejected:
                    var activities5 = GetActivitiesIdFromProviders(providers);
                    contents = _contentStore.FilterByApproval(contents, activities5.Select(a => a.Id).ToList(), new ApprovalStatus[] { ApprovalStatus.Rejected }, _currentUserAccessor.ClaimsPrincipal.GetName());
                    break;
                case ContentFilterProfile.DeletePending:
                    contents = contents.Where(c => c.Status == MediaStatus.Removed);
                    break;
                default:
                    break;
            }
            return contents;
        }
        public Task<IQueryable<Content>> GetQueryByFilterProfileAsync(ContentFilterProfile filterProfile, FilterModel filterModel = null, string materialStatus = null, params Guid[] providers) => GetQueryByFilterProfileAsync(filterProfile, filterModel, materialStatus, null, providers);
        public async Task<IQueryable<Content>> GetQueryByFilterProfileWithTitleAsync(ContentFilterProfile filterProfile, FilterModel filterModel = null, string materialStatus = null, string title = null, params Guid[] providers)
        {
            IQueryable<Content> contents
                = (filterModel != null && !string.IsNullOrEmpty(filterModel.SearchText)) ? await _contentStore.FilterByTextAsync(filterModel, materialStatus) : await _contentStore.QueryWithMaterialStatusAsync(materialStatus);
            if (!string.IsNullOrEmpty(title))
            {
                contents = await _contentStore.FilterTitleVIAsync(contents, title);
            }
            if (filterProfile != ContentFilterProfile.ApprovalPendingByUser && User.Identity.IsAuthenticated)
            {
                contents = await contents.AuthorizeAsync(ResourceAuthorization, ContentOperations.Read);
            }

            if (filterProfile != ContentFilterProfile.DeletePending)
            {
                contents = contents.Where(c => c.Status != MediaStatus.Removed && c.Status != MediaStatus.Purged);
            }
            switch (filterProfile)
            {
                case ContentFilterProfile.HasFiles:
                    var assetTypes = new List<Guid>();

                    assetTypes.AddRange(_options.AssetTypes.Production ?? new Guid[] { });
                    assetTypes.AddRange(_options.AssetTypes.Broadcast ?? new Guid[] { });
                    assetTypes.AddRange(_options.AssetTypes.Temporary ?? new Guid[] { });
                    assetTypes.AddRange(_options.AssetTypes.Distribution ?? new Guid[] { });
                    assetTypes.Add(_options.AssetTypes.Docs);

                    contents = _contentStore.FilterByAssetType(contents, assetTypes.Where(t => t != Guid.Empty).Distinct().ToArray(), null);
                    break;
                case ContentFilterProfile.HasWebFile:
                    contents = _contentStore.FilterByAssetType(contents, new Guid[] { _options.AssetTypes.Web });
                    break;
                case ContentFilterProfile.NoFile:
                    contents = _contentStore.FilterNonAsset(contents);
                    break;
                case ContentFilterProfile.MyContent:
                    contents = _contentStore.FilterByAuthor(contents, _currentUserAccessor.ClaimsPrincipal.GetName());
                    break;
                case ContentFilterProfile.ApprovalPending:
                    var activities = GetActivitiesIdFromProviders(providers);
                    contents = _contentStore.FilterByApproval(contents, activities.Select(a => a.Id).ToList(), new ApprovalStatus[] { ApprovalStatus.Pending });
                    break;
                case ContentFilterProfile.ApprovalPendingByUser:
                    activities = GetActivitiesIdFromProviders(providers);
                    var activityProgrammes = this.GetActivityProgrammes(activities);
                    var activityGroups = this.GetActivityGroups(activities);
                    contents = _contentStore.FilterByApproval(contents, activityProgrammes, activityGroups, new ApprovalStatus[] { ApprovalStatus.Pending }, null);
                    break;
                case ContentFilterProfile.UploadPending:
                    var activities2 = new List<Activity>();
                    var uploadActivities = _options?.Workflow?.UploadActivities;
                    if (uploadActivities != null && uploadActivities.Length > 0)
                    {
                        activities2 = uploadActivities.ToList();
                    }
                    else
                    {
                        activities2 = GetActivitiesIdFromProviders(_options.Workflow.UploadProviders);
                    }
                    contents = _contentStore.FilterByActivity(contents, activities2.Select(a => a.Id).ToList(), new TaskState[] { TaskState.Pending });
                    foreach (var requirement in activities2.Select(a => new WorkflowAuthorizationRequirement { Name = a.Key }))
                    {
                        contents = await contents.AuthorizeAsync(ResourceAuthorization, requirement);
                    }
                    break;
                case ContentFilterProfile.Approved:
                    var activities3 = GetActivitiesIdFromProviders(providers);
                    contents = _contentStore.FilterByApproval(contents, activities3.Select(a => a.Id).ToList(), new ApprovalStatus[] { ApprovalStatus.Accepted, ApprovalStatus.Rejected }, _currentUserAccessor.ClaimsPrincipal.GetName());
                    break;
                case ContentFilterProfile.Accepted:
                    var activities4 = GetActivitiesIdFromProviders(providers);
                    contents = _contentStore.FilterByApproval(contents, activities4.Select(a => a.Id).ToList(), new ApprovalStatus[] { ApprovalStatus.Accepted }, _currentUserAccessor.ClaimsPrincipal.GetName());
                    break;
                case ContentFilterProfile.Rejected:
                    var activities5 = GetActivitiesIdFromProviders(providers);
                    contents = _contentStore.FilterByApproval(contents, activities5.Select(a => a.Id).ToList(), new ApprovalStatus[] { ApprovalStatus.Rejected }, _currentUserAccessor.ClaimsPrincipal.GetName());
                    break;
                case ContentFilterProfile.DeletePending:
                    contents = contents.Where(c => c.Status == MediaStatus.Removed);
                    break;
                default:
                    break;
            }
            return contents;
        }
        public async Task<bool> IsContentApprovedAsync(Guid id)
        {
            var approvals = await _contentStore.GetApprovalStatesByProvidersAsync(id, _options.Workflow?.MediaCensorProviders ?? new Guid[] { });
            if (approvals == null)
            {
                return false;
            }
            return approvals.Any(a => a.State == TaskState.Succeeded);
        }

        public async Task<IQueryable<Content>> FilterByApprovalAsync(IQueryable<Content> query, IEnumerable<Guid> activitiesId, IEnumerable<ApprovalStatus> statuses, string user = null)
        {
            var activities = await _contentStore.GetActivitiesByIdAsync(activitiesId);
            var contents = _contentStore.FilterByApproval(query, activitiesId, statuses, user);
            foreach (var requirement in activities.Select(a => new WorkflowAuthorizationRequirement { Name = a.Key }))
            {
                contents = await contents.AuthorizeAsync(ResourceAuthorization, requirement);
            }
            return contents;
        }

        public async Task<IQueryable<Content>> FilterByActivityAsync(IQueryable<Content> query, IEnumerable<Guid> activitiesId, IEnumerable<TaskState> statuses, string user = null)
        {
            var activities = await _contentStore.GetActivitiesByIdAsync(activitiesId);
            var contents = _contentStore.FilterByActivity(query, activitiesId, statuses, user);
            foreach (var requirement in activities.Select(a => new WorkflowAuthorizationRequirement { Name = a.Key }))
            {
                contents = await contents.AuthorizeAsync(ResourceAuthorization, requirement);
            }
            return contents;
        }

        public async Task<IQueryable<Content>> FilterByOrgUnitAsync(IQueryable<Content> query, IEnumerable<Guid> orgUnitIds)
        {
            var contents = _contentStore.FilterByOrgUnit(query, orgUnitIds);
            return contents;
        }

        public async Task<OperationResult> DeletePermanentlyAsync(Guid id, bool deleteAssetPermanently, bool force)
        {
            try
            {
                var message = "";
                var count = 0;

                var (state, content) = await ReadByIdAsync(id, ContentOperations.AdminDelete);
                if (!state.Succeeded)
                {
                    return state;
                }

                if (deleteAssetPermanently)
                {
                    var (deleteAssetState, count1) = await _assetStore.DeletePermanentlyByContentAsync(id);
                    count = count1;
                    message = deleteAssetState.Succeeded ? "Delete assets permanently success" : ("Delete assets permanently failed. " + deleteAssetState.ToString());
                    if (!deleteAssetState.Succeeded)
                    {
                        deleteAssetState = await _assetStore.RemoveByContentAsync(id);
                        message += deleteAssetState.Succeeded ? "\nRemove assets success" : ("\nRemove assets failed. " + deleteAssetState.ToString());
                    }
                }
                else
                {
                    var deleteAssetState = await _assetStore.RemoveByContentAsync(id);
                    message = deleteAssetState.Succeeded ? "Remove assets success" : ("Remove assets failed. " + deleteAssetState.ToString());
                }
                var any = _assetStore.Query().Any(a => a.ContentId == id);
                if (!any || force)
                {
                    if (_workflowStore != null)
                    {
                        var disableWfState = await _workflowStore.DisableByExternalIdAsync(id);
                        if (!disableWfState.Succeeded)
                        {
                            message += " - " + disableWfState.ToString();
                        }
                    }
                    await _contentStore.DeletePermanentlyAsync(id);
                    return new OperationResult { Message = message, Data = count }.OperationSucceeded();
                }
                else
                {
                    return OperationResult.Failed(null, "Content's assets not clean");
                }
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task<OperationResult> UpdateRangeAsync(IEnumerable<Content> data)
        {
            try
            {
                await _contentStore.UpdateRangeAsync(data);
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task<OperationResult> DeleteRangeAsync(IEnumerable<Content> data)
        {
            foreach (var item in data)
            {
                item.Status = MediaStatus.Removed;
                item.RemovedDate = DateTimeOffset.Now;
                item.RemovedUser = UserAccessor.ClaimsPrincipal.GetName();
            }
            var state = await UpdateRangeAsync(data);
            if (state.Succeeded)
            {
                foreach (var item in data)
                {
                    var changedFields = new Dictionary<string, object?>();
                    changedFields.Add(nameof(Content.Status), MediaStatus.Removed.StringValue());
                    await NotificationService.NoticeAsync(item, new ContentChangeEvent() { Name = "Removed", ContentId = item.Id, ChangedFields = changedFields, ChangedProperties = new Dictionary<string, object?>() });
                }
            }
            return state;
        }

        public async Task<OperationResult> SetOrganizationalUnitAsync(Guid id, Guid orgUnitId)
        {
            try
            {
                //var model = await _contentOrganizationalUnitStore.FindAsync(c => c.ContentId == id && c.OrganizationalUnitId == orgUnitId);
                //if (model == null) {
                //    var (state, model1) = await _contentOrganizationalUnitStore.AddAsync(new ContentOrganizationalUnit {
                //        ContentId=id,
                //        OrganizationalUnitId = orgUnitId
                //    });
                //    return state;
                //}
                var model = await _contentStore.GetByIdAsync(id);
                if (model != null)
                {
                    model.OUId = orgUnitId;
                    return await _contentStore.UpdateAsync(model);
                }
                return OperationResult.Failed(null, "Content not found");
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }


        public IQueryable<Content> QueryByGroups(IEnumerable<Guid> groupIds)
        {
            var query = _contentStore.QueryContentOnly();
            return _contentStore.FilterByOrgUnit(query, groupIds);
        }

        public async Task<OperationResult> UpdateLiveStatusAsync(Guid id, bool isLive)
        {
            try
            {
                await _contentStore.UpdateLiveStatusAsync(id, isLive);
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task<OperationResult> MarkAsArchivedAsync(params Guid[] ids)
        {
            try
            {
                var items = await _contentStore.FindAllAsync(c => ids.Contains(c.Id));
                var authorizedItems = (await items.AsQueryable().AuthorizeAsync(ResourceAuthorization, ContentOperations.Archiving)).ToList();
                //var unauthorizedItems = items.Where(c => !authorizedItems.Select(i => i.Id).Contains(c.Id));

                await _contentStore.UpdateRangeAsync(authorizedItems.Select(i => { i.Archived = true; return i; }));

                return (new OperationResult { Data = authorizedItems.Select(i => i.Id).ToArray() }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex));
            }
        }

        public async Task<OperationResult> AddRunLogAsync(ContentRunLogs contentRun)
        {
            try
            {
                var contentRunlogExists = await _contentRunLogsStore.FindAsync(m => m.ContentId == contentRun.ContentId && m.DateTime == contentRun.DateTime && m.Issuer == contentRun.Issuer);
                if (contentRunlogExists == null)
                {
                    var rs = await _contentRunLogsStore.AddAsync(contentRun);
                    if (rs.State.Succeeded)
                    {
                        var content = await _contentStore.RunCountAsync(contentRun.ContentId, contentRun.DateTime);
                        var op = new OperationResult { Data = content };
                        op.OperationSucceeded();
                        return (op);
                    }
                    return OperationResult.Failed(null, "Has error when add ContentRunlog");
                }
                else
                {
                    var sucessOp = new OperationResult { Data = contentRunlogExists, Message = "DateTime of ContentRunlog already exists" };
                    sucessOp.OperationSucceeded();
                    return sucessOp;
                }



            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task<OperationResult> SetRunCountAsync(Guid id, int count, DateTimeOffset? lastRun)
        {
            try
            {
                var content = await _contentStore.SetRunCountAsync(id, count, lastRun);


                var op = new OperationResult { Data = content };
                op.OperationSucceeded();
                return op;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task<(OperationResult State, IQueryable<ContentRunLogs> Data)> GetRunLogsAsync(Guid id)
        {
            await Task.Yield();
            return (OperationResult.Success, _contentRunLogsStore.Query().Where(r => r.ContentId == id));
        }

        //public async Task<IEnumerable<Content>> LoadOrganizationalUnitsAsync(IEnumerable<Content> contents)
        //{
        //    var cIds = contents.ToList().Select(c => c.Id);
        //    var orgUnits = await _contentOrganizationalUnitStore.FindAllAsync(co => cIds.Contains(co.ContentId));

        //    return contents.Select(c=> {
        //        c.ContentOrganizationalUnits = orgUnits.Where(ou => ou.ContentId == c.Id).ToArray();
        //        return c;
        //    });
        //}

        #region History
        public async Task<IEnumerable<(Asset asset, AssetDownload history)>> GetDownloadHistoryOfContentAsync(Guid id)
        {
            var assets = _assetStore.Query()
                .Where(a => a.ContentId == id)
                .Where(a => (a.Status == MediaStatus.Online && a.ReferenceType == null) || a.ReferenceType != ReferenceType.UploadPart).ToList();
            var histories = from h in _historyDownloadStore.Query().Where(d => d.Status == DownloadStatus.Completed)
                            join a in assets on h.AssetId equals a.Id into temp
                            from t in temp
                            select new { Asset = t, DownloadHistory = h };
            //var downloadHistory = HistoryDownloadStore.Query()
            //    .Join(assets, h => h.AssetId, a => a.Id, (h, a) => new { Asset = a, DownloadHistory = h })
            //    .ToList();
            var result = new List<(Asset, AssetDownload)>();
            foreach (var history in histories)
            {
                var item = (history.Asset, history.DownloadHistory);
                result.Add(item);
            }
            return result;
        }

        //async Task<Content> IContentProvider.GetAsync(Guid id)
        //{
        //    var (state, content) = await GetByIdAsync(id, ContentOperations.Read);
        //    state.ThrowIfNotSuccess();
        //    return content;
        //}


        #endregion

        public async Task<OperationResult> UpdateMaterialStatusAsync(Content content, string state)
        {
            var rs = await _contentStore.UpdateMaterialStatusAsync(content, state);
            if (rs.Succeeded)
            {
                var noticeState = await NotificationService.NoticeAsync(content, new ContentMaterialNoticeEvent() { Name = state });
                _logger.LogDebug("[UpdateContentMaterialStatusAsync]contentId = {0} & message = {1}", content.Id, noticeState);
            }
            return rs;
        }

        public async Task<OperationResult> SetThumbnailAssetIdAsync(Guid id, Guid assetId)
        {
            var content = await Store.GetByIdAsync(id);
            if (content == null)
            {
                return OperationResult.Failed(null, "Content not found");
            }

            try
            {
                var model = new ContentThumbnailModel
                {
                    Properties = content.Properties
                };
                model.ThumbnailAssetId = assetId;
                content.Properties = model.Properties;
                var thumbnailJsonObj = new Dictionary<string, object>();
                thumbnailJsonObj.Add(nameof(ContentThumbnailModel.ThumbnailAssetId), assetId);
                await _contentStore.UpdatePropertiesAsync(content.Id, thumbnailJsonObj);
                return OperationResult.Success;

            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        //Dashboard
        public async Task<IQueryable<Content>> GetContentsByUserAsync(string startDate, string endDate, Guid? programId)
        {
            IQueryable<Content> contents = _contentStore.Query();
            contents = _contentStore.FilterByAuthorWithDate(contents, _currentUserAccessor.ClaimsPrincipal.GetName(), startDate, endDate, programId);
            return contents;
        }
        public async Task<IQueryable<Content>> GetContentsOfCurrentUserForComponentAsync(string user)
        {
            return await _contentStore.GetContentsOfCurrentUserForComponentAsync(user);
        }

        public async Task<OperationResult> RestoreMultipleByStatusAsync(Guid[] ids)
        {
            try
            {
                return await _contentStore.RestoreMultipleByStatusAsync(ids);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> IsApproverAsync(Guid[] providersId)
        {
            var isApprove = await _distributedCache.GetStringAsync(User.GetName() + "_Approver");
            if (string.IsNullOrEmpty(isApprove))
            {
                var result = (IsApproverFactory(providersId));
                await _distributedCache.SetStringAsync(User.GetName() + "_Approver", JsonConvert.SerializeObject(result), new DistributedCacheEntryOptions()
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
                });
                return result;
            }
            return JsonConvert.DeserializeObject<bool>(isApprove);
        }

        bool IsApproverFactory(Guid[] providersId)
        {
            var activities = GetActivitiesIdFromProviders(providersId);
            var progs = this.GetActivityProgrammes(activities);
            return progs.Any();

        }


    }
}
