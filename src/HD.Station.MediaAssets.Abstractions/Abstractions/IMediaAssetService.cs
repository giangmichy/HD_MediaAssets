using HD.Station.MediaAssets.Core.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets
{
    public interface IMediaAssetService
    {
        Task<List<AssetType>> LstMainAssetTypeAsync();
        Task<AssetType> GetPreviewAssetTypeAsync();
        Task<StorageLocation> GetStorageLocationAsync(Guid storageLocationId);
        Task<IEnumerable<ILocationInfo>> LstLocationsAccessAsync(Guid storageLocationId);
        Task<AssetType> GetDocsAssetTypeAsync();


        #region Get data by assetId
        Task<MediaAsset> GetMediaAssetAsync(Guid assetId);
        Task<List<AssetPart>> LstAssetPartByAssetId(Guid assetId);
        Task<List<string>> LstPreviewUrlAsync(Guid assetId);
        Task<List<string>> LstUncPathAsync(Guid assetId);
        Task<Asset> GetAssetWithLocationAsync(Guid assetId);
        Task<List<string>> LstDocsUrlAsync(Guid assetId);

        #endregion
        #region Get data by assetType
        Task<List<Asset>> LstAssetByTypeIdAsync(Guid externalId, Guid assetTypeId);
        Task<List<StorageLocation>> LstStorageLocationAsync(Guid assetTypeId);
        #endregion
        #region Change mediaasset
        Task<OperationResult> ActiveAssetAsync(Asset asset);
        Task AddAssetAsync(Asset asset);
        Task AddAssetReferenceAsync(List<AssetPart> lstAssetPart);
        Task SetAssetReferenceAsync(List<AssetPart> lstAssetPart, Guid assetTypeId);
        Task AddMediaAssetAsync(MediaAsset mediaAsset, Guid assetId);
        #endregion

        #region Content
        IQueryable<Producer> GetAllProducersAsync();
        Task<Producer> GetProducerAsync(Guid producerId);
        Task<OperationResult> CreateProducerAsync(Producer producer);
        Task<OperationResult> DeleteProducerAsync(Producer producer);
        Task<OperationResult> UpdateProducerAsync(Producer producer);
        #endregion
    }
}
