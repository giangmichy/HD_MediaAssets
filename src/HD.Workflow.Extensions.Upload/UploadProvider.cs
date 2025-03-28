using HD.Data;
using HD.Station.ComponentModel;
using HD.Station.Contents;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.WebComponents.Upload;
using HD.Workflow.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace HD.Workflow.Extensions
{
    public class UploadProvider : ProviderBase
    {
        protected IStore<AssetType, Guid> AssetTypeStore { get; set; }
        protected IStore<StorageLocation, Guid> StorageLocationStore { get; set; }
        protected IStore<AssetFilterProfile, Guid> AssetFilterProfileStore { get; set; }
        protected IServiceProvider ServiceProvider { get; set; }


        public UploadProvider(
            IStore<AssetType, Guid> assetTypeStore,
            IStore<StorageLocation, Guid> storageStore,
            IStore<AssetFilterProfile, Guid> filterStore,
            IServiceProvider serviceProvider,
            /*ILogManager logManager, */IMemoryCache mc,
            IStateStore<DefaultProvider> stateStore) : base(serviceProvider, /*logManager,*/ mc, stateStore)
        {
            AssetTypeStore = assetTypeStore;
            StorageLocationStore = storageStore;
            AssetFilterProfileStore = filterStore;
            ServiceProvider = serviceProvider;
        }

        public override List<ParamInfoModel> HardDefinedParameters()
        {
            var Parameters = new List<ParamInfoModel> {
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
                }
            };

            Parameters.Add(new ParamInfoModel()
            {
                Name = UploadParamterName.ASSET_TYPE,
                Prompt = "Asset type",
                DefaultValue = null,
                SettableOnWorkflow = false,
                FormInputType = FormInputType.Select,
                ValueOptions = new ValueOptions()
                {
                    IncludeDataset = true,
                    Dataset = (AssetTypeValueOptionsAsync().GetAwaiter().GetResult())
                }
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = UploadParamterName.STORAGE_LOCATION_ID,
                Prompt = "Storage location",
                DefaultValue = null,
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Select,
                ValueOptions = new ValueOptions()
                {
                    IncludeDataset = true,
                    Dataset = (StorageLocationValueOptionsAsync().GetAwaiter().GetResult())
                }
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = UploadParamterName.BACKUP_STORAGE_LOCATION_IDs,
                Prompt = "Backup storage locations",
                DefaultValue = null,
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Multiselect,
                ValueOptions = new ValueOptions()
                {
                    IncludeDataset = true,
                    Dataset = (StorageLocationValueOptionsAsync().GetAwaiter().GetResult())
                }
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = UploadParamterName.MI_PROFILE,
                Prompt = "Validate profile",
                DefaultValue = null,
                SettableOnWorkflow = false,
                FormInputType = FormInputType.Select,
                ValueOptions = new ValueOptions()
                {
                    IncludeDataset = true,
                    Dataset = (MIProfileValueOptionsAsync().GetAwaiter().GetResult())
                }
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = UploadParamterName.ALLOW_TRANSCODE_REQUEST,
                Prompt = "Allow confirmation for request transcode invalid file",
                DefaultValue = null,
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Checkbox
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = UploadParamterName.ALLOW_OVERWRITE,
                Prompt = "Allow overwrite completed upload",
                DefaultValue = null,
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Checkbox
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = "ReplaceAsset",
                Prompt = "Replace other assets of same type by remove them",
                DefaultValue = false,
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Checkbox
            });

            Parameters.Add(new ParamInfoModel
            {
                Name = "CheckFilenameSameContent",
                Prompt = "Check filename same content",
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Select,
                ValueOptions = new ValueOptions
                {
                    IncludeDataset = true,
                    Dataset = new List<ValueOption>
                    {
                        new ValueOption
                        {
                            Text = "Code",
                            Value = "ContentCode"
                        },
                        new ValueOption
                        {
                            Text = "Name",
                            Value = "ContentName"
                        },
                        new ValueOption
                        {
                            Text = "Code - Name",
                            Value = "Program"
                        },
                    }
                }
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = "CreateOwnerAsset",
                Prompt = "Create owner asset",
                DefaultValue = false,
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Checkbox
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = "OwnerAssetTypeId",
                Prompt = "Owner asset type",
                DefaultValue = null,
                SettableOnWorkflow = false,
                FormInputType = FormInputType.Select,
                ValueOptions = new ValueOptions()
                {
                    IncludeDataset = true,
                    Dataset = (AssetTypeValueOptionsAsync().GetAwaiter().GetResult())
                }
            });

            Parameters.Add(new ParamInfoModel()
            {
                Name = "IsLockForRawIngest",
                Prompt = "Is Lock For Raw Ingest",
                DefaultValue = false,
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Checkbox,
            });
            Parameters.Add(new ParamInfoModel()
            {
                Name = "IsLockForBooking",
                Prompt = "Is Lock For Booking",
                DefaultValue = false,
                SettableOnWorkflow = true,
                FormInputType = FormInputType.Checkbox,
            });

            var baseParameters = base.HardDefinedParameters() ?? new List<ParamInfoModel>();
            return baseParameters.Merge(Parameters);
        }
        async Task<List<ValueOption>> AssetTypeValueOptionsAsync()
        {
            return await GetOrCreateAsync("UploadProvider.AssetTypeValueOptions", AssetTypeValueOptionsFactoryAsync);
        }
        async Task<List<ValueOption>> AssetTypeValueOptionsFactoryAsync(ICacheEntry arg)
        {
            return (await AssetTypeStore.FindAllAsync(a => true))
                .Select(at => new ValueOption() { Text = at.Name, Value = at.Id.ToString() })
                .ToList();
        }

        async Task<List<ValueOption>> StorageLocationValueOptionsAsync()
        {
            return await GetOrCreateAsync("UploadProvider.StorageLocationValueOptions", StorageLocationValueOptionsFactoryAsync);
        }
        async Task<List<ValueOption>> StorageLocationValueOptionsFactoryAsync(ICacheEntry arg)
        {
            return (await StorageLocationStore.FindAllAsync(a => true))
                .Select(at => new ValueOption() { Text = at.Name, Value = at.Id.ToString() })
                .ToList();
        }

        async Task<List<ValueOption>> MIProfileValueOptionsAsync()
        {
            return await GetOrCreateAsync("UploadProvider.MIProfileValueOptions", MIProfileValueOptionsFactoryAsync);
        }
        async Task<List<ValueOption>> MIProfileValueOptionsFactoryAsync(ICacheEntry arg)
        {
            return (await AssetFilterProfileStore.FindAllAsync(a => true))
                .Select(at => new ValueOption() { Text = at.Name, Value = at.Id.ToString() })
                .ToList();
        }

        private async Task<TItem> GetOrCreateAsync<TItem>(object key, Func<ICacheEntry, Task<TItem>> factory, bool fetch = false)
        {
            if (fetch)
            {
                MemCache.Set(key, factory.Invoke(MemCache.CreateEntry(key)).GetAwaiter().GetResult());
            }
            return await MemCache.GetOrCreateAsync(key, factory);
        }


        public async override Task UpdateActivityStateAsync(Guid workflowId, WorkflowActivityInstance activity)
        {

            var logger = ServiceProvider.GetService<ILogger<UploadProvider>>();
            logger?.LogDebug($"[Content] [UpdateActivityStateAsync] {JsonConvert.SerializeObject(activity)}");
            try
            {
                var assetId = activity.Parameters.GetOption<Guid>("$AssetId");
                var externalId = activity.Parameters.GetOption<Guid>("$ExternalId");
                var assetTypeId = activity.Parameters.GetOption<Guid>(UploadParamterName.ASSET_TYPE);
                var store = ServiceProvider.GetService<IAssetStore>();
                var contenStore = ServiceProvider.GetService<IContentStore>();
                var replace = activity.Parameters.GetOption<bool>("ReplaceAsset");
                var isLockForRawIngest = activity.Parameters.GetOption<bool>("IsLockForRawIngest");
                var isLockForBooking = activity.Parameters.GetOption<bool>("IsLockForBooking");


                if (replace && assetId != Guid.Empty && assetTypeId != Guid.Empty && store != null && externalId != Guid.Empty && activity.State == TaskState.Succeeded)
                {
                    var others = (await store.FindAllAsync(a => a.ContentId == externalId && a.AssetTypeId == assetTypeId && a.Status != MediaStatus.Removed && a.Id != assetId))
                        .Select(a => { a.Status = MediaStatus.Removed; a.RemovedDate = DateTimeOffset.Now; return a; });
                    var (state, count) = await store.UpdateRangeAsync(others);
                    if (state.Succeeded)
                    {
                        logger?.LogInformation($"Replaced {count} assets");
                    }
                    else
                    {
                        logger?.LogError($"Error when replace assets {state.ToString()}");
                    }
                }
                else
                {
                    logger?.LogInformation($"Do not replace assets. replace: {replace}, assetId: {assetId}, assetTypeId: {assetTypeId}, store: {store != null}");
                }

                var assetOptions = ServiceProvider.GetRequiredService<IOptionsSnapshot<AssetOptions>>();
                var createOwnerAsset = activity.Parameters.GetOption<bool>("CreateOwnerAsset");
                var ownerAssetTypeId = activity.Parameters.GetOption<Guid>("OwnerAssetTypeId");
                if (createOwnerAsset && ownerAssetTypeId != Guid.Empty && store != null)
                {
                    var asset = await store.ReadByIdAsync(assetId);
                    if (asset == null)
                    {
                        logger?.LogError("Asset {asetId} could not be found.", assetId);
                    }
                    else
                    {
                        var ownerAsset = new Asset
                        {
                            ContentId = asset.ContentId,
                            AssetTypeId = ownerAssetTypeId,
                            FileName = asset.FileName,
                            Name = asset.Name,
                            FileType = FileType.Video,
                            Status = MediaStatus.Offline
                        };
                        var (state, added) = await store.AddAsync(ownerAsset);
                        if (state.Succeeded && added != null)
                        {
                            var refState = await store.SetReferenceAssetsAsync(added, new Asset[] { asset });
                            if (!refState.Succeeded)
                            {
                                logger?.LogError("Can not set reference to owner asset. {Reason}", refState.ToString());
                            }

                        }
                        else
                        {
                            logger?.LogError("Can not add owner asset. {Reason}", state.ToString());
                        }





                    }
                }
                else if (createOwnerAsset)
                {
                    logger?.LogError("OwnerAssetTypeId was not configured or asset store was not registered.");
                }

                if (contenStore != null && store != null)
                {
                    var asset = await store.ReadByIdAsync(assetId);
                    if (asset == null)
                    {
                        logger?.LogError("Asset {assetId} could not be found.", assetId);

                    }
                    else
                    {
                        var content = await contenStore.GetByIdAsync(asset.ContentId.Value);
                        if (content != null)
                        {
                            if ((isLockForBooking || isLockForRawIngest))
                            {
                                content.IsLockedForBooking = isLockForBooking && activity.State == TaskState.Succeeded;
                                content.IsLockedForRawIngest = isLockForRawIngest && activity.State == TaskState.Succeeded;
                            }
                            content.IsFinalFileAvailable = (asset.AssetTypeId == assetOptions.Value.AssetTypes.Final) ? activity.State == TaskState.Succeeded : false;
                            var updateContent = await contenStore.UpdateAsync(content);
                            if (updateContent.Succeeded)
                            {
                                logger?.LogInformation("Add lock for succeeded", updateContent.ToString());
                            }

                        }
                        else
                        {
                            logger?.LogError("Can not find content");
                        }
                    }


                }
                else
                {
                    logger?.LogError("Content store or asset store was not registered.");
                }
            }
            catch (Exception ex)
            {
                logger?.LogError($"Error when replace assets {ex.Message}", ex);
            }
            await base.UpdateActivityStateAsync(workflowId, activity);

        }
    }
}
