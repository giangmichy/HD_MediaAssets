using System.Collections.Generic;
using HD.Station.Contents;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.Upload.Abstractions;
using HD.Workflow;
using HD.Workflow.Core;
using HD.Workflow.Extensions.Upload;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Station.WebComponents.Upload
{
    internal class UploadDataProvider : UploadDataProviderBase
    {
        private IWorkflowService _workflowService;
        private IWorkflowStore _workflowStore;

        private MimeTypeService _mimeTypeService;

        private UploadTypeProvider _uploadTypeProvider;

        public UploadDataProvider(UploadTypeProvider uploadTypeProvider
            , IMimeTypeStore mimeTypeStore
            , IStorageLocationAccessStore storageLocationAccessStore
            , IAssetStore assetStore
            , BinManager binManager
            , IWorkflowService workflowService
            , IWorkflowStore workflowStore
            , IMediaAssetService mediaAssetService
            , ILogger<UploadDataProvider> logger
            , IServiceProvider serviceProvider
            , MimeTypeService mimeTypeService
            ) : base(uploadTypeProvider, mimeTypeStore, storageLocationAccessStore, assetStore, binManager, mediaAssetService, logger, serviceProvider)
        {

            _workflowService = workflowService;
            _workflowStore = workflowStore;
            _mimeTypeService = mimeTypeService;
            _uploadTypeProvider = uploadTypeProvider;
        }

        async Task UpdateWorkflowAsync(Guid externalId, Guid uploadTypeId, TaskState state, Guid assetId, string assetFileName, IDictionary<string, object> options)
        {
            if (uploadTypeId == Guid.Empty)
            {
                return;
            }
            var (result, mainWorkflow) = await _workflowStore.GetByExternalIdAsync(externalId);
            if (mainWorkflow != null)
            {
                IDictionary<string, object> wfOptions = new Dictionary<string, object>
                {
                    { "WorkflowId", mainWorkflow.Id },
                    { "ActivityId", uploadTypeId },
                    { "State", state },
                    //{ "Note", reason },
                    //{ "User", user},
                    { "$AssetId", assetId},
                    { "$AssetFileName", assetFileName },
					//{ "$TranscodeRequest", transcodeRequest},
					//{ "[$TranscodeRequest]", transcodeRequest}
				};
                if (options != null)
                {
                    wfOptions = wfOptions.MergeOptions(options);
                }
                var rs = await _workflowService.SetWorkStateAsync(wfOptions);
                if (rs.State == TaskState.Failed)
                {
                    throw new Exception("Update workflow error. " + rs.Message);
                }
            }
        }

        public override async Task<(UploadingAsset Asset, bool AlreadyExists)> AddAssetAsync(UploadingAsset asset, bool listSections, bool listLocations)
        {
            if (string.IsNullOrEmpty(asset.FileType))
            {
                asset.FileType = _mimeTypeService.GetDirectoryName(asset.LocalFileName);
            }
            var rs = await base.AddAssetAsync(asset, listSections, listLocations);
            try
            {
                if (!rs.AlreadyExists)
                {
                    await UpdateWorkflowAsync(asset.ExternalId, asset.UploadTypeId, TaskState.Processing, asset.Id, asset.FileName, null);
                    Logger.LogDebug($"Workflow changed. new status: {TaskState.Processing.DisplayValue()}, asset added {asset.Id}");
                }
            }
            catch (Exception ex)
            {

            }

            return rs;
        }


        protected override async Task<List<UploadLocationEndpoint>> LstStorageLocationAccessAsync(UploadingAsset asset)
        {
            var uploadType = await _uploadTypeProvider.GetUploadTypeAsync(asset.ExternalId, asset.UploadTypeId);
            if (uploadType == null)
            {
                throw new Exception("Upload type cannot be null");
            }

            var lstStorageLocationAccess = await StorageLocationAccessStore
                .Query().AsNoTracking().Include(s => s.StorageLocationAccessZone)
                .Where(s => s.StorageLocationId == uploadType.StorageLocationId
                || (uploadType.LstBackupStorageLocationId != null && uploadType.LstBackupStorageLocationId.Contains(s.StorageLocationId)))
                .ToListAsync()
               ;
            var lstUploadLocationAccess = new List<UploadLocationEndpoint>();
            foreach (var s in lstStorageLocationAccess)
            {
                if (!Enum.TryParse(s.AccessType.StringValue(), out Protocol p))
                {
                    p = Protocol.NotSupported;
                }
                lstUploadLocationAccess.Add(new UploadLocationEndpoint()
                {
                    Id = s.Id,
                    Host = s.Host,
                    Name = s.Name,
                    Identity = s.Identity,
                    Password = s.Password,
                    Port = s.Port ?? 21,
                    Readable = s.Readable,
                    Writeable = s.Writeable,
                    Path = s.Path,
                    Secure = s.Secure,
                    Protocol = p,
                    LocationId = s.StorageLocationId,
                    LocationName = s.StorageLocation?.Name,
                    Zones = s.StorageLocationAccessZone?.Select(z => z.AccessZoneId)?.ToArray()
                });
            }
            return lstUploadLocationAccess;
        }

        public override async Task<(UploadingAsset Asset, bool Changed)> CheckAssetUploadSuccessAsync(UploadingAsset uploadingAsset, bool isAppend)
        {
            var start = DateTimeOffset.Now;
            var last = DateTimeOffset.Now;
            Logger.LogDebug($"[Upload][WFDataProvider][UploadSuccess] starting get asset {TimeHelper.ToStringBySystemTimeZoneId(start)}");
            var asset = await AssetStore.ReadByIdAsync(uploadingAsset.Id);
            Logger.LogDebug($"[Upload][WFDataProvider][UploadSuccess] complete get asset {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
            last = DateTimeOffset.Now;
            var changed = false;
            if (asset != null)
            {
                var online = asset.Status == MediaStatus.Online;

                var (state, isCompleted, mainAsset) = await CheckAssetUploadSuccessAsync(asset, uploadingAsset, isAppend);
                Logger.LogDebug($"[Upload][WFDataProvider][UploadSuccess] call base {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}");
                last = DateTimeOffset.Now;

                state.ThrowIfNotSuccess();
                if (state.Succeeded && !online)
                {
                    changed = true;
                    uploadingAsset.Status = UploadStatus.Success;
                    if (isCompleted)
                    {
                        var options = new Dictionary<string, object> {
                            { "User", uploadingAsset.UploadedUser } ,
                            { "$TranscodeRequest", uploadingAsset.TranscodeRequest},
                            { "[$TranscodeRequest]", uploadingAsset.TranscodeRequest},
                            { "$UploadedEndpointId", uploadingAsset.LstLocationAccess?.FirstOrDefault()?.Id ?? Guid.Empty }
                        };
                        if (!string.IsNullOrEmpty(asset.MediaAsset?.ContainerFormat))
                        {
                            options["$MatchedFormat"] = asset.MediaAsset.ContainerFormat;
                        }
                        await UpdateWorkflowAsync(uploadingAsset.ExternalId, uploadingAsset.UploadTypeId, TaskState.Succeeded, mainAsset.Id, mainAsset.FileName, options);
                        Logger.LogDebug($"[Upload][WFDataProvider][UploadSuccess] update wf {TimeHelper.ToHumanDuration(DateTimeOffset.Now - last)}. Total: {TimeHelper.ToHumanDuration(DateTimeOffset.Now - start)}");
                    }
                }
            }
            return (uploadingAsset, changed);
        }


        public override async Task<(UploadingAsset Asset, bool Changed)> UpdateAssetStatusAsync(UploadingAsset uploadingAsset, UploadStatus status, string reason)
        {
            if (status != UploadStatus.Success)
            {
                var rs = await base.UpdateAssetStatusAsync(uploadingAsset, status, reason);
                if (rs.Changed)
                {
                    try
                    {
                        TaskState activityState = TaskState.Empty;
                        if (status == UploadStatus.Error) { activityState = TaskState.Failed; }
                        if (status == UploadStatus.Canceled) { activityState = TaskState.Pending; }
                        if (status == UploadStatus.Uploading) { activityState = TaskState.Processing; }
                        var options = new Dictionary<string, object> {
                            { "Note", reason },
                            { "$UploadedEndpointId", uploadingAsset.LstLocationAccess?.FirstOrDefault()?.Id ?? Guid.Empty }
                        };
                        await UpdateWorkflowAsync(uploadingAsset.ExternalId, uploadingAsset.UploadTypeId, activityState, uploadingAsset.Id, uploadingAsset.FileName, options);
                        Logger.LogDebug($"Workflow changed. new status: {activityState.DisplayValue()}, upload status: {status.DisplayValue()}");
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Cannot change workflow state. " + ex.Message);
                    }
                }
                return rs;
            }
            return (null, false);
        }

        protected override async Task<(OperationResult, Asset)> ImportInternalAsync(UploadingAsset asset, Guid locationId, string reason = "")
        {
            var (result, value) = await base.ImportInternalAsync(asset, locationId, reason);
            if (result.Succeeded)
            {

                var uploadTypeId = asset.UploadTypeId;
                if (uploadTypeId == Guid.Empty)
                {
                    var uploadType = await _uploadTypeProvider.FindUploadTypeByAssetTypeAsync(asset.ExternalId, asset.AssetTypeId);
                    if (uploadType == null)
                    {
                        return (new OperationResult { Message = $"Asset imported but cannot update workflow. Upload type was not found or not ready to upload. Asset type: {asset.AssetTypeId}" }.OperationSucceeded(), value);
                    }
                    uploadTypeId = uploadType.Id;

                }
                else
                {
                    var uploadType = await UploadTypeProvider.GetUploadTypeAsync(asset.ExternalId, asset.UploadTypeId);
                    if (uploadType == null)
                    {
                        return (new OperationResult { Message = $"Asset imported but cannot update workflow. Upload type was not found or not ready to upload. Asset type: {asset.AssetTypeId}" }.OperationSucceeded(), value);
                    }
                }

                try
                {
                    var options = new Dictionary<string, object> {
                        { "Note", reason }, { "User", asset.UploadedUser } ,
                        { "$TranscodeRequest", asset.TranscodeRequest},
                        { "[$TranscodeRequest]", asset.TranscodeRequest},
                    };

                    if (!string.IsNullOrEmpty(asset.MediaInfo))
                    {
                        try
                        {
                            var dict = JsonConvert.DeserializeObject<IDictionary<string, string>>(asset.MediaInfo);
                            if (dict.ContainsKey("General.applyRuleFormat"))
                            {
                                options["$MatchedFormat"] = dict["General.applyRuleFormat"];
                            }
                        }
                        catch (Exception) { }
                    }

                    if (asset.Options != null && asset.Options.Any())
                    {
                        foreach (var option in asset.Options)
                        {
                            options[option.Key] = option.Value;
                        }
                    }
                    Logger.LogDebug($"[Upload][ImportInternalAsync] asset : {asset.FileName}");
                    Logger.LogDebug($"[Upload][ImportInternalAsync] options : {JsonConvert.SerializeObject(options)}");
                    var skipAddJob = options.ContainsKey("SkipAddJob") && bool.Parse(options["SkipAddJob"].ToString());
                    if (!skipAddJob)
                    {
                        await UpdateWorkflowAsync(asset.ExternalId, uploadTypeId, TaskState.Succeeded, value.Id, asset.FileName, options);
                    }
                    return (new OperationResult { Message = $"Asset imported. Workflow update succeeded" }.OperationSucceeded(), value);
                }
                catch (Exception ex)
                {
                    return (new OperationResult { Message = $"Asset imported. Workflow update failed {ex.Message}" }.OperationSucceeded(), value);
                }
            }
            return (result, value);
        }

        protected override async Task<(OperationResult, Asset)> ImportInternalSubAssetsAsync(UploadingAsset asset, Guid locationId, List<UploadingAsset> subAssets, string reason = "")
        {
            var (result, value) = await base.ImportInternalSubAssetsAsync(asset, locationId, subAssets, reason);
            if (result.Succeeded)
            {

                var uploadTypeId = asset.UploadTypeId;
                if (uploadTypeId == Guid.Empty)
                {
                    var uploadType = await _uploadTypeProvider.FindUploadTypeByAssetTypeAsync(asset.ExternalId, asset.AssetTypeId);
                    if (uploadType == null)
                    {
                        return (new OperationResult { Message = $"Asset imported but cannot update workflow. Upload type was not found or not ready to upload. Asset type: {asset.AssetTypeId}" }.OperationSucceeded(), value);
                    }
                    uploadTypeId = uploadType.Id;

                }
                else
                {
                    var uploadType = await UploadTypeProvider.GetUploadTypeAsync(asset.ExternalId, asset.UploadTypeId);
                    if (uploadType == null)
                    {
                        return (new OperationResult { Message = $"Asset imported but cannot update workflow. Upload type was not found or not ready to upload. Asset type: {asset.AssetTypeId}" }.OperationSucceeded(), value);
                    }
                }

                try
                {
                    var options = new Dictionary<string, object> {
                        { "Note", reason }, { "User", asset.UploadedUser } ,
                        { "$TranscodeRequest", asset.TranscodeRequest},
                        { "[$TranscodeRequest]", asset.TranscodeRequest},
                    };

                    if (!string.IsNullOrEmpty(asset.MediaInfo))
                    {
                        try
                        {
                            var dict = JsonConvert.DeserializeObject<IDictionary<string, string>>(asset.MediaInfo);
                            if (dict.ContainsKey("General.applyRuleFormat"))
                            {
                                options["$MatchedFormat"] = dict["General.applyRuleFormat"];
                            }
                        }
                        catch (Exception) { }
                    }
                    if (asset.Options != null && asset.Options.Any())
                    {
                        foreach (var option in asset.Options)
                        {
                            options[option.Key] = option.Value;
                        }
                    }
                    await UpdateWorkflowAsync(asset.ExternalId, uploadTypeId, TaskState.Succeeded, value.Id, asset.FileName, options);
                    return (new OperationResult { Message = $"Asset imported. Workflow update succeeded" }.OperationSucceeded(), value);
                }
                catch (Exception ex)
                {
                    return (new OperationResult { Message = $"Asset imported. Workflow update failed {ex.Message}" }.OperationSucceeded(), value);
                }
            }
            return (result, value);
        }
    }
}
