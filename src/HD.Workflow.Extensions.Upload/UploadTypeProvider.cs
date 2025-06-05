using HD.Station.MediaAssets;
using HD.Station.Security;
using HD.Station.Upload.Abstractions;
using HD.Workflow;
using HD.Workflow.Core;
using HD.Workflow.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace HD.Station.WebComponents.Upload
{
    internal class UploadTypeProvider : IUploadTypeProvider<UploadType>
    {
        IWorkflowService WorkflowService;
        IWorkflowStore WorkflowStore { get; set; }
        IAssetFilterProfileStore AssetFilterStore { get; set; }
        private WorkflowProviderOptions _wfOptions => _workflowUploadOptionsMonitor.CurrentValue;
        IOptionsMonitor<WorkflowProviderOptions> _workflowUploadOptionsMonitor;
        private UploadOptions _options => _uploadOptionsMonitor.CurrentValue;
        IOptionsMonitor<UploadOptions> _uploadOptionsMonitor;
        IResourceAuthorizationService _authorization;
        IHttpContextAccessor _httpAccessor;
        ILogger _logger;

        public UploadTypeProvider(
            IAssetFilterProfileStore assetFilterStore,
            IWorkflowService workflowService,
            IWorkflowStore workflowStore,
            IResourceAuthorizationService authorization,
            IHttpContextAccessor httpContextAccessor,
            IOptionsMonitor<WorkflowProviderOptions> wfOptionsMonitor,
            IOptionsMonitor<UploadOptions> uploadOptionsMonitor,
            ILogger<UploadTypeProvider> logger)
        {
            WorkflowService = workflowService;
            WorkflowStore = workflowStore;
            AssetFilterStore = assetFilterStore;
            _workflowUploadOptionsMonitor = wfOptionsMonitor;
            _uploadOptionsMonitor = uploadOptionsMonitor;
            _authorization = authorization;
            _httpAccessor = httpContextAccessor;
            _logger = logger;
        }
        /// <summary>
        /// Get upload types of main workflow, return Activity's id and Activity's name
        /// </summary>
        /// <param name="externalId"></param>
        /// <returns>List<UploadType></returns>
        public Task<IEnumerable<UploadType>> GetUploadTypesAsync(Guid externalId, params Guid[] providers)
        {
            return GetUploadTypesByProviderAsync(externalId, providers.Length>0 ? providers : _wfOptions.UploadActivityProviders.ToArray());
        }

        bool AllowOverwrite(WorkflowActivityInstance activity)
        {
            return (activity.State == TaskState.Succeeded
                && (activity.Parameters?.GetOption<bool>(UploadParamterName.ALLOW_OVERWRITE) ?? false))
                || (activity.State == TaskState.Processing && activity.CreatedAt != null
                && (DateTimeOffset.Now - (DateTimeOffset)activity.CreatedAt).TotalSeconds > _options.ExpiryTime);
        }

        public async Task<UploadType> GetUploadTypeAsync(Guid externalId, Guid typeId)
        {
            var (state, workflow) = await WorkflowStore.GetByExternalIdAsync(externalId);
            if (!state.Succeeded || workflow == null) { return null; }
            var activities = await WorkflowService.LstActivityInstanceAsync(workflow, null, new List<Guid>() { typeId });
            var a = activities.FirstOrDefault();
            var authorize = _httpAccessor.HttpContext.User.Identity.IsAuthenticated ?
                await _authorization.AuthorizeAsync(_httpAccessor.HttpContext.User,
                TaskState.Processing.ToOperationAuthorizationRequirement(),
                new ActivityAuthorizeModel
                {
                    WorkflowId = workflow.Id,
                    ExternalId = workflow.ExternalId,
                    ActivityKey = a.Parameters?.GetOption<string>("_ActivityKey"),
                    Options = a.Parameters
                }) : OperationResult.Success;

            if (authorize.Succeeded)
            {
                return new UploadType()
                {
                    Name = a.Parameters?.GetOption<string>("_ActivityKey") ?? a.ActivityName,
                    DisplayName = a.ActivityDescription,
                    Id = a.ActivityId,
                    AssetTypeId = GetAssetTypeId(a),
                    MIProfileId = a.Parameters?.GetOption<Guid>(UploadParamterName.MI_PROFILE) ?? Guid.Empty,
                    FileAccept = a.Parameters?.GetOption<string>(UploadParamterName.FILE_ACCEPT),
                    FileExtensions = a.Parameters?.GetOption<IEnumerable<string>>(UploadParamterName.FILE_EXTENSIONS),
                    StorageLocationId = GetStorageLocationId(a),
                    LstBackupStorageLocationId = GetBackupStorageLocationIds(a),
                    Options = a.Parameters
                };
            }
            else
            {
                throw new UnauthorizedAccessException(a.ActivityName);
            }
        }

        Guid GetAssetTypeId(WorkflowActivityInstance activity)
        {
            return activity.Parameters?.GetOption<Guid>(UploadParamterName.ASSET_TYPE) ?? Guid.Empty;
        }


        public async Task<string> GetMIConfigAsync(Guid profileId)
        {
            var profile = await AssetFilterStore.ReadByIdAsync(profileId);
            if (profile != null)
            {
                return profile.SerializedString;
            }
            return null;
        }

        Guid GetStorageLocationId(WorkflowActivityInstance acivity)
        {
            return acivity.Parameters?.GetOption<Guid>(UploadParamterName.STORAGE_LOCATION_ID) ?? Guid.Empty;
        }

        List<Guid> GetBackupStorageLocationIds(WorkflowActivityInstance acivity)
        {
            return acivity.Parameters?.GetOption<List<Guid>>(UploadParamterName.BACKUP_STORAGE_LOCATION_IDs);
        }

        public async Task<IEnumerable<UploadType>> GetIngestTypesAsync(Guid externalId)
        {
            var (state, workflow) = await WorkflowStore.GetByExternalIdAsync(externalId);
            if (workflow == null)
            {
                return new List<UploadType>();
            }

            var activities = await WorkflowService.LstActivityInstanceAsync(workflow, _wfOptions.IngestActivityProviders.ToList(), null);
            _logger.LogDebug($"[GetIngestTypes] providers: {JsonConvert.SerializeObject(_wfOptions.IngestActivityProviders)}. Activities: {JsonConvert.SerializeObject(activities)}");
            var rs = new List<UploadType>();
            var notUpload = new Dictionary<string, string>();
            foreach (var a in activities.OrderBy(ac => ac.ActivityName))
            {
                var overwrite = AllowOverwrite(a);
                var authorize = await _authorization.AuthorizeAsync(_httpAccessor.HttpContext.User,
                    TaskState.Processing.ToOperationAuthorizationRequirement(),
                    new ActivityAuthorizeModel
                    {
                        WorkflowId = workflow.Id,
                        ExternalId = workflow.ExternalId,
                        ActivityKey = a.Parameters?.GetOption<string>("_ActivityKey"),
                        Options = a.Parameters
                    });
                if (!authorize.Succeeded)
                {
                    notUpload.Add(a.ActivityName, "Unauthorized");
                    continue;
                }
                if (a.State == a.GetStartupState() || overwrite || a.State == TaskState.Failed)
                {
                    var name = a.Parameters?.GetOption<string>("_ActivityKey") ?? a.ActivityName;

                    rs.Add(new UploadType()
                    {
                        Name = name,
                        DisplayName = a.ActivityDescription,
                        Id = a.ActivityId,
                        AssetTypeId = GetAssetTypeId(a),
                        MIProfileId = a.Parameters?.GetOption<Guid>(UploadParamterName.MI_PROFILE) ?? Guid.Empty,
                        FileAccept = a.Parameters?.GetOption<string>(UploadParamterName.FILE_ACCEPT),
                        FileExtensions = a.Parameters?.GetOption<IEnumerable<string>>(UploadParamterName.FILE_EXTENSIONS),
                        StorageLocationId = GetStorageLocationId(a),
                        LstBackupStorageLocationId = GetBackupStorageLocationIds(a),
                        IsOverwite = overwrite,
                        Options = a.Parameters
                    });
                }
            }
            if (!rs.Any() && notUpload.Any())
            {
                throw new Exception(string.Join(", ", notUpload.Select(kvp => $"{kvp.Key}: {kvp.Value}")));
            }
            _logger.LogDebug($"[GetIngestTypes] result: {JsonConvert.SerializeObject(rs)}");
            return rs.OrderBy(t => t.Options.GetOption<int?>("DisplayOrder")??0);
        }

        public async Task<UploadType> FindUploadTypeAsync(Guid externalId, Func<UploadType, bool> predicate)
        {
            var (state, workflow) = await WorkflowStore.GetByExternalIdAsync(externalId);
            if (!state.Succeeded || workflow == null) { return null; }
            var activities = await WorkflowService.LstActivityInstanceAsync(workflow, _wfOptions.UploadActivityProviders.ToList(), null);
            var rs = activities.Select(a =>
            {
                var name = a.Parameters?.GetOption<string>("_ActivityKey") ?? a.ActivityName;
                var overwrite = AllowOverwrite(a);
                var type = new UploadType()
                {
                    Name = name,
                    DisplayName = a.ActivityDescription,
                    Id = a.ActivityId,
                    AssetTypeId = GetAssetTypeId(a),
                    MIProfileId = a.Parameters?.GetOption<Guid>(UploadParamterName.MI_PROFILE) ?? Guid.Empty,
                    FileAccept = a.Parameters?.GetOption<string>(UploadParamterName.FILE_ACCEPT),
                    FileExtensions = a.Parameters?.GetOption<IEnumerable<string>>(UploadParamterName.FILE_EXTENSIONS),
                    StorageLocationId = GetStorageLocationId(a),
                    LstBackupStorageLocationId = GetBackupStorageLocationIds(a),
                    IsOverwite = overwrite,
                    Options = a.Parameters
                };
                return type;
            }).Where(predicate).FirstOrDefault();
            return rs;
        }

        public async Task<UploadType> FindUploadTypeByAssetTypeAsync(Guid externalId, Guid assetTypeId)
        {
            var (state, workflow) = await WorkflowStore.GetByExternalIdAsync(externalId);
            if (!state.Succeeded || workflow == null) { return null; }
            var activities = await WorkflowService.LstActivityInstanceAsync(workflow, _wfOptions.UploadActivityProviders.ToList(), null);
            var rs = activities
                .Where(a => GetAssetTypeId(a) == assetTypeId)
                .Select(a =>
                    {
                        var name = a.Parameters?.GetOption<string>("_ActivityKey") ?? a.ActivityName;
                        var overwrite = AllowOverwrite(a);
                        var type = new UploadType()
                        {
                            Name = name,
                            DisplayName = a.ActivityDescription,
                            Id = a.ActivityId,
                            AssetTypeId = GetAssetTypeId(a),
                            MIProfileId = a.Parameters?.GetOption<Guid>(UploadParamterName.MI_PROFILE) ?? Guid.Empty,
                            FileAccept = a.Parameters?.GetOption<string>(UploadParamterName.FILE_ACCEPT),
                            FileExtensions = a.Parameters?.GetOption<IEnumerable<string>>(UploadParamterName.FILE_EXTENSIONS),
                            StorageLocationId = GetStorageLocationId(a),
                            LstBackupStorageLocationId = GetBackupStorageLocationIds(a),
                            IsOverwite = overwrite,
                            Options = a.Parameters
                        };
                        return type;
                    }).FirstOrDefault();
            return rs;
        }

        public async Task<IEnumerable<UploadType>> GetUploadTypesByProviderAsync(Guid externalId, params Guid[] providers)
        {
            var start = DateTimeOffset.Now;
            var start1 = DateTimeOffset.Now;

            var (state, workflow) = await WorkflowStore.GetByExternalIdAsync(externalId);
            if (!state.Succeeded || workflow == null)
            {
                return new List<UploadType>();
            }

            _logger.LogDebug($"[GetUploadTypesByProvider] Get workflow instance {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start)}");
            start = DateTimeOffset.Now;

            var activities = await WorkflowService.LstActivityInstanceAsync(workflow, providers.ToList(), null, false);

            _logger.LogDebug($"[GetUploadTypesByProvider] List activiy instances {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start)}");

            var rs = new List<UploadType>();
            var notUpload = new Dictionary<string, string>();
            foreach (var a in activities.OrderByDescending(ac => ac.ActivityName))
            {
                if (a.Disabled)
                {
                    notUpload.Add(a.ActivityName, "Disabled");
                    continue;
                }
                var overwrite = AllowOverwrite(a);
                if (a.State == a.GetStartupState() || overwrite || a.State == TaskState.Failed)
                {
                    var name = a.Parameters?.GetOption<string>("_ActivityKey") ?? a.ActivityName;

                    start = DateTimeOffset.Now;
                    var authorize = _httpAccessor.HttpContext.User.Identity.IsAuthenticated ?
                        await _authorization.AuthorizeAsync(_httpAccessor.HttpContext.User,
                        TaskState.Processing.ToOperationAuthorizationRequirement(),
                        new ActivityAuthorizeModel
                        {
                            WorkflowId = workflow.Id,
                            ExternalId = workflow.ExternalId,
                            ActivityKey = a.Parameters?.GetOption<string>("_ActivityKey"),
                            Options = a.Parameters
                        }) : OperationResult.Success;

                    _logger.LogDebug($"[GetUploadTypesByProvider] Authorize activity instance {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start)}");
                    if (!authorize.Succeeded)
                    {
                        notUpload.Add(a.ActivityName, "Unauthorized");
                    }
                    else
                    {
                        rs.Add(new UploadType()
                        {
                            Name = name,
                            DisplayName = a.ActivityDescription,
                            Id = a.ActivityId,
                            AssetTypeId = GetAssetTypeId(a),
                            MIProfileId = a.Parameters?.GetOption<Guid>(UploadParamterName.MI_PROFILE) ?? Guid.Empty,
                            FileAccept = a.Parameters?.GetOption<string>(UploadParamterName.FILE_ACCEPT),
                            FileExtensions = a.Parameters?.GetOption<IEnumerable<string>>(UploadParamterName.FILE_EXTENSIONS),
                            StorageLocationId = GetStorageLocationId(a),

                            LstBackupStorageLocationId = GetBackupStorageLocationIds(a),
                            IsOverwite = overwrite,
                            Options = a.Parameters
                        });
                    }
                }
                else if (!overwrite)
                {
                    notUpload.Add(a.ActivityName, "Overwrite not allowed");
                }
            }
            if (!rs.Any())
            {
                if (notUpload.Any(kvp => kvp.Value == "Unauthorized"))
                    throw new UnauthorizedAccessException(string.Join(", ", notUpload.Select(kvp => $"{kvp.Key}: {kvp.Value}")));
                if (notUpload.Any())
                    throw new Exception(string.Join(", ", notUpload.Select(kvp => $"{kvp.Key}: {kvp.Value}")));
            }
            _logger.LogDebug($"[GetUploadTypesByProvider] Total {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start1)}");
            return rs.OrderBy(t => t.Options.GetOption<int?>("DisplayOrder") ?? 0);
        }

        public Task<IEnumerable<UploadType>> GetIngestTypesByWorkflowAsync(Guid workflowId) => throw new NotImplementedException();
        public Task<IEnumerable<UploadType>> GetUploadTypesByWorkflowAsync(Guid workflowId, params Guid[] providers) => throw new NotImplementedException();
        public Task<IEnumerable<Station.Upload.Models.UploadEndpoint>> GetEndpointsAsync(Station.Upload.Models.UploadInitAsset request) => throw new NotImplementedException();
        public Task<Station.Upload.Models.UploadOptions> GetUploadOptionsAsync(Station.Upload.Models.UploadInitAsset request) => throw new NotImplementedException();

        private async Task<IEnumerable<UploadType>> GetUploadTypesInternalAsync(Workflow.Data.Workflow workflow, Guid[] providers)
        {
            var start = DateTimeOffset.Now;
            var start1 = DateTimeOffset.Now;
            if (workflow == null)
            {
                _logger.LogWarning("[GetUploadTypesInternal] Workflow is null");
                return new List<UploadType>();
            }

            _logger.LogDebug($"[GetUploadTypesInternal] Get workflow instance {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start)}");
            start = DateTimeOffset.Now;

            var activities = await WorkflowService.LstActivityInstanceAsync(workflow, providers.ToList(), null, false);
            _logger.LogDebug($"[GetUploadTypesInternal] Found {activities.Count()} activities");

            _logger.LogDebug($"[GetUploadTypesInternal] List activity instances {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start)}");

            var rs = new List<UploadType>();
            var notUpload = new Dictionary<string, string>();
            foreach (var a in activities.OrderByDescending(ac => ac.ActivityName))
            {
                if (a.Disabled)
                {
                    _logger.LogDebug($"[GetUploadTypesInternal] Activity {a.ActivityName} is disabled");
                    notUpload.Add(a.ActivityName, "Disabled");
                    continue;
                }
                var overwrite = AllowOverwrite(a);
                if (a.State == a.GetStartupState() || overwrite || a.State == TaskState.Failed)
                {
                    var name = a.Parameters?.GetOption<string>("_ActivityKey") ?? a.ActivityName;
                    _logger.LogDebug($"[GetUploadTypesInternal] Processing activity {name}");

                    start = DateTimeOffset.Now;
                    var authorize = _httpAccessor.HttpContext.User.Identity.IsAuthenticated ?
                        await _authorization.AuthorizeAsync(_httpAccessor.HttpContext.User,
                        TaskState.Processing.ToOperationAuthorizationRequirement(),
                        new ActivityAuthorizeModel
                        {
                            WorkflowId = workflow.Id,
                            ExternalId = workflow.ExternalId,
                            ActivityKey = a.Parameters?.GetOption<string>("_ActivityKey"),
                            Options = a.Parameters
                        }) : OperationResult.Success;

                    _logger.LogDebug($"[GetUploadTypesInternal] Authorization result for {name}: {authorize.Succeeded}");
                    if (!authorize.Succeeded)
                    {
                        _logger.LogWarning($"[GetUploadTypesInternal] Activity {name} is unauthorized. Reason: {authorize.Message}");
                        notUpload.Add(name, "Unauthorized");
                    }
                    else
                    {
                        _logger.LogDebug($"[GetUploadTypesInternal] Adding upload type for activity {name}");
                        rs.Add(new UploadType()
                        {
                            Name = name,
                            DisplayName = a.ActivityDescription,
                            Id = a.ActivityId,
                            AssetTypeId = GetAssetTypeId(a),
                            MIProfileId = a.Parameters?.GetOption<Guid>(UploadParamterName.MI_PROFILE) ?? Guid.Empty,
                            FileAccept = a.Parameters?.GetOption<string>(UploadParamterName.FILE_ACCEPT),
                            FileExtensions = a.Parameters?.GetOption<IEnumerable<string>>(UploadParamterName.FILE_EXTENSIONS),
                            StorageLocationId = GetStorageLocationId(a),
                            LstBackupStorageLocationId = GetBackupStorageLocationIds(a),
                            IsOverwite = overwrite,
                            Options = a.Parameters
                        });
                    }
                }
                else 
                {
                    _logger.LogDebug($"[GetUploadTypesInternal] Activity {a.ActivityName} state {a.State} does not match required states");
                }
            }
            if (!rs.Any() && notUpload.Any())
            {
                var message = string.Join(", ", notUpload.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
                _logger.LogWarning($"[GetUploadTypesInternal] No upload types found. Unauthorized activities: {message}");
                throw new Exception(message);
            }
            _logger.LogDebug($"[GetUploadTypesInternal] Found {rs.Count} upload types");
            return rs.OrderBy(t => t.Options.GetOption<int?>("DisplayOrder")??0);
        }
    }
}
