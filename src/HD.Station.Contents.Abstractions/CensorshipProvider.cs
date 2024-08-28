using HD.Station;
using HD.Station.ComponentModel;
using HD.Station.Contents;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Workflow.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace HD.Workflow.Core
{
    //[Service(ServiceType = typeof(IActivityProvider))]
    public class CensorshipProvider : ProviderBase
    {
        private ILogger _logger;
        private IRequestStore _requestStore;
        private IApprovalStateStore _approvalStore;
        private IApprovalTypeStore _approvalTypeStore;
        private IApprovalLevelStore _approvalLevelStore;
        private static readonly TaskState[] _States = new TaskState[] { TaskState.Empty, TaskState.Pending, TaskState.Succeeded, TaskState.Failed };
        private IContentApprovalStore _contentApprovalStore;
        private IContentsManager _contentsManager;
        private IContentLogStore _contentLogStore;
        private IStringLocalizer _s;
        private INotificationService _notificationService;
        private IMediaAssetService _mediaAssetService;
        private IAssetStore _assetStore;
        public CensorshipProvider(IServiceProvider serviceProvider,
            /*ILogManager logManager,*/ IMemoryCache mc,
            ILogger<CensorshipProvider> logger,
            IContentApprovalStore stateStore,
            IRequestStore requestStore,
            IApprovalStateStore approvalStore,
            IApprovalTypeStore approvalTypeStore,
             IApprovalLevelStore approvalLevelStore,
            INotificationService notificationService,
            IAssetStore assetStore
            , IContentsManager contentsManager
            , IMediaAssetService mediaAssetService
            )
            : base(serviceProvider, /*logManager,*/ mc, stateStore)
        {
            _contentApprovalStore = stateStore;
            _requestStore = requestStore;
            _approvalStore = approvalStore;
            _approvalTypeStore = approvalTypeStore;
            _approvalLevelStore = approvalLevelStore;
            _logger = logger;
            _contentsManager = contentsManager;
            _contentLogStore = serviceProvider.GetService<IContentLogStore>();
            _s = serviceProvider.GetService<IStringLocalizer<CensorshipProvider>>();
            _notificationService = notificationService;
            _mediaAssetService = mediaAssetService;
            _assetStore = assetStore;
        }

        public override TaskState[] States
        {
            get
            {
                return _States;
            }
        }


        public override List<ParamInfoModel> HardDefinedParameters()
        {
            var Parameters = new List<ParamInfoModel>
            {
                new ParamInfoModel()
                {
                    Name = "OperationAuthorizationRequirement",
                    Prompt = "Operation authorization requirement",
                    DefaultValue = null,
                    SettableOnWorkflow = false,
                    FormInputType = FormInputType.Select,
                    ValueOptions = new ValueOptions()
                    {
                        IncludeDataset = true,
                        Dataset = new List<ValueOption>
                    {
                        new ValueOption{Value = WorkflowOperations.RequestPending.Name, Text = WorkflowOperations.RequestPending.Name},
                        new ValueOption{Value = WorkflowOperations.RequestProcessing.Name, Text = WorkflowOperations.RequestProcessing.Name},
                        new ValueOption{Value = WorkflowOperations.RequestResult.Name, Text = WorkflowOperations.RequestResult.Name}
                    }
                    }
                },
                new ParamInfoModel()
                {
                    Name = "LevelId",
                    Prompt = "Approval level",
                    DefaultValue = null,
                    SettableOnWorkflow = false,
                    FormInputType = FormInputType.Select,
                    ValueOptions = new ValueOptions()
                    {
                        IncludeDataset = true,
                        Dataset = (GetApprovalLevelOptionsAsync().GetAwaiter().GetResult())
                    }
                },
                new ParamInfoModel()
                {
                    Name = "LockEditing",
                    Prompt = "Lock Editing",
                    DefaultValue = false,
                    SettableOnWorkflow = false,
                    FormInputType = FormInputType.Checkbox,
                    ValueOptions = new ValueOptions()
                    {
                        IncludeDataset = true,
                        Dataset = EnumUtil.GetValues<TaskState>().Select(a=>new ValueOption(){ Text = a.DisplayValue(), Value = a.StringValue() }).ToList()
                    }
                }
            };

            var baseParameters = base.HardDefinedParameters() ?? new List<ParamInfoModel>();
            return baseParameters.Merge(Parameters);
        }

        async Task<List<ValueOption>> GetApprovalLevelOptionsAsync()
        {
            return (await _approvalLevelStore.FindAllAsync(l => true)).Select(l => new ValueOption
            {
                Text = l.Name,
                Value = l.Id.ToString()
            }).ToList();
        }

        public override async Task UpdateActivityStateAsync(Guid workflowId, WorkflowActivityInstance activity)
        {
            var requestId = activity.Parameters.GetOption<Guid>("$RequestId");
            var levelId = activity.Parameters.GetOption<Guid>("LevelId");
            var externalId = activity.Parameters.GetOption<Guid>("$ExternalId");
            var lockEditing = activity.Parameters.GetOption<TaskState[]>("LockEditing");
            var contentRating = activity.Parameters.GetOption<string>("ContentRating");
            var logs = new List<ContentLog>();
            var lockeditContent = (lockEditing?.Contains(activity.State) ?? false);
            var setContentRating = !string.IsNullOrEmpty(contentRating);
            var configContentRating = activity.Parameters.ContainsKey("Rating");
            var configLockEditContent = activity.Parameters.ContainsKey("LockEditing");
            var finalAcceptedMediaAsset = activity.Parameters.GetOption<bool>("FinalAcceptedMediaAsset");
            var asid = activity.Parameters.GetOption<Guid>("$AssetId");
            _logger.LogDebug($"[CensorshipProviderLog] {activity.ActivityName} {JsonConvert.SerializeObject(activity.Parameters)}");
            _logger.LogDebug($"[CensorshipProviderLog] AssetId:  {asid}");
            var checkLockEditContent = (lockeditContent && configLockEditContent);
            var checkSetRatingContent = (setContentRating && configContentRating && (new List<TaskState>() { TaskState.Failed, TaskState.Succeeded }.Contains(activity.State)));
            if (checkLockEditContent || checkSetRatingContent)
            {
                //Update Content
                try
                {
                    var (oResult, content) = await _contentsManager.GetByIdAsync(externalId);
                    if (oResult.Succeeded && content != null)
                    {
                        if (checkLockEditContent)
                        {
                            content.IsLockedForEditing = true;
                            _logger.LogDebug($"[CensorshipProvider][Update Approval] Update content locked for editng");
                            logs.Add(new ContentLog()
                            {
                                ContentId = content.Id,
                                Name = $"{activity.ActivityName}",
                                Description = $"Request set Locked edit content on Activity state = {activity.State.DisplayValue()}"
                            });
                        }
                        if (checkSetRatingContent)
                        {
                            content.Rating = contentRating;
                            _logger.LogDebug($"[CensorshipProvider][Update Approval] Update content rating : {contentRating}");
                            logs.Add(new ContentLog()
                            {
                                ContentId = content.Id,
                                Name = $"{activity.ActivityName}",
                                Description = $"Request set content rating = {content.Rating}"
                            });
                        }
                        var updateContent = await _contentsManager.UpdateAsync(content);
                        _logger.LogDebug($"[CensorshipProvider][Update Approval] requestId: {requestId}, levelId: {levelId}, ContentId = {externalId} & update content & Update = {updateContent.Succeeded} & Message = {updateContent.Message}");
                        if (updateContent.Succeeded)
                        {
                            logs.Add(new ContentLog
                            {
                                ContentId = content.Id,
                                Name = $"{activity.ActivityName}",
                                Description = $"Update content succeeded"
                            });
                        }
                        else
                        {
                            logs.Add(new ContentLog
                            {
                                ContentId = content.Id,
                                Name = $"{activity.ActivityName}",
                                Description = $"Update content failed {updateContent.Exception?.Message ?? updateContent.Message}"
                            });
                        }
                    }
                    else
                    {
                        _logger.LogWarning($"[CensorshipProvider][Update Approval] requestId: {requestId}, levelId: {levelId}, ContentId = {externalId} & update content & Message = {oResult.Message ?? "Content null"}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"[CensorshipProvider][Update Approval] requestId: {requestId}, levelId: {levelId}, ContentId = {externalId} & update content & Message = {ex.Message}");
                }
            }

            if (requestId != Guid.Empty && levelId != Guid.Empty && (activity.State != TaskState.Empty))
            {
                // Approve request
                try
                {
                    var request = await _requestStore.ReadByIdAsync(requestId);
                    if (request != null && request.State == RequestState.Active)
                    {
                        await _approvalStore.ApproveRequestByLevelAsync(new ApprovalState
                        {
                            RequestId = request.Id,
                            ApprovalLevelId = levelId,
                            State = GetApprovalStatus(activity.State),
                            Reason = activity.Note,
                            ContentId = externalId
                        });

                        logs.Add(new ContentLog
                        {
                            ContentId = externalId,
                            Name = "Request was approved",
                            Description = $"Request for {request.ApprovalType.Name} was {activity.State.DisplayValue()}"
                        });
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning($"[CensorshipProvider][Update Approval] error: {ex.Message}, requestId: {requestId}, levelId: {levelId}");
                }
            }
            else if (requestId == Guid.Empty && levelId != Guid.Empty
               && (activity.State == TaskState.Pending || activity.State == TaskState.Processing))
            {

                // Create new approve request
                var assetId = activity.Parameters.GetValueOrDefault<Guid>("$AssetId");
                var approvalTypeId = activity.Parameters.GetValueOrDefault<Guid>("ApprovalTypeId");
                if (approvalTypeId != Guid.Empty)
                {
                    try
                    {
                        var (state, request) = await _requestStore.AddAsync(new Request
                        {
                            AssetId = assetId,
                            ApprovalTypeId = approvalTypeId,
                            ContentId = externalId,
                            StartDate = DateTimeOffset.Now,
                            State = RequestState.New,
                            Status = ApprovalStatus.Pending
                        });
                        if (state.Succeeded)
                        {
                            activity.Note += $"Created request {request.Id}";
                            var activeState = await _requestStore.ActiveRequestAsync(request.Id);
                            if (activeState.Succeeded)
                            {
                                await _approvalStore.ApproveRequestByLevelAsync(new ApprovalState
                                {
                                    RequestId = request.Id,
                                    ApprovalLevelId = levelId,
                                    State = GetApprovalStatus(activity.State),
                                    Reason = activity.Note,
                                    ContentId = externalId
                                });

                                logs.Add(new ContentLog
                                {
                                    ContentId = externalId,
                                    Name = "Request was created",
                                    Description = $"Request for {request.ApprovalType.Name} was created"
                                });
                            }
                        }

                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            else
            {
                _logger.LogWarning($"[CensorshipProvider][Update Approval] requestId: {requestId}, levelId: {levelId}");

            }

            //check FinalAcceptedMediaAsset
            if (finalAcceptedMediaAsset)
            {
                _logger.LogDebug($"[CensorshipProviderLog] finalAcceptedMediaAsset:  {finalAcceptedMediaAsset}");
                if (activity.State == TaskState.Succeeded)
                {
                    var (oResult, content) = await _contentsManager.GetByIdAsync(externalId);
                    var assetId = activity.Parameters.GetValueOrDefault<Guid>("$AssetId");
                    _logger.LogDebug($"[CensorshipProviderLog] assetId:  {assetId}");
                   
                        var assetTypeId = activity.Parameters.GetValueOrDefault<Guid>("AssetTypeId");
                        var notic = new AssetCensorshipNoticEvent { Name = "Approved", AssetId = assetId };
                        if (assetTypeId != Guid.Empty)
                        {
                            var assets = await _mediaAssetService.GetLstActivatedAssetAsync(externalId);
                            if (assets != null)
                            {
                                notic.AssetIds = assets.Where(a => a.AssetTypeId == assetTypeId).Select(a => a.Id).ToList();
                                
                            }
                            var asset = assets?.FirstOrDefault(a => a.AssetTypeId == assetTypeId);
                            if (asset != null)
                            {
                                _logger.LogDebug($"Found active asset for asset type {assetTypeId}");
                                assetId = asset.Id;
                                notic.AssetId = assetId;
                            }
                            else
                            {
                                _logger.LogDebug($"Not found active asset for asset type {assetTypeId}");
                            }
                        }
                        else
                        {
                            _logger.LogDebug($"Not found AssetTypeId in activity parameters");
                        }
                        var notice = await _notificationService.NoticeAsync(content, notic);
                        //var stateAsset = await _assetStore.UpdateRangeApprovalStateAsync(new List<Guid> { assetId }, MediaApprovalState.Approved);
                   
                    var assetIdsString = activity.Parameters.GetValueOrDefault<object>("AssetIds");
                    var assetIds = JsonConvert.DeserializeObject<List<Guid>>(assetIdsString?.ToString() ?? "") ?? new List<Guid>();
                    assetIds.Add(assetId);

                    if (assetIds != null && assetIds.Count() > 0)
                    {
                        var stateAsset = await _assetStore.UpdateRangeApprovalStateAsync(assetIds, ApprovalStatus.Accepted);
                    }
                }
                else if (activity.State == TaskState.Failed)
                {
                    //update state asset
                    var assetIdsString = activity.Parameters.GetValueOrDefault<object>("AssetIds");
                    var assetIds = JsonConvert.DeserializeObject<List<Guid>>(assetIdsString?.ToString() ?? "");

                    if (assetIds != null && assetIds.Count() > 0)
                    {
                        var stateAsset = await _assetStore.UpdateRangeApprovalStateAsync(assetIds, ApprovalStatus.Rejected);
                    }

                }
            }
            (await _contentApprovalStore.SetActivityStateAsync(workflowId, activity)).ThrowIfNotSuccess();
            try
            {
                await _contentLogStore.AddRangeAsync(logs);
            }
            catch { }

        }

        ApprovalStatus GetApprovalStatus(TaskState state)
        {
            return state == TaskState.Succeeded ? ApprovalStatus.Accepted
                : state == TaskState.Failed ? ApprovalStatus.Rejected
                : state == TaskState.Pending || state == TaskState.Processing ? ApprovalStatus.Pending
                : ApprovalStatus.Empty;
        }
    }
}
