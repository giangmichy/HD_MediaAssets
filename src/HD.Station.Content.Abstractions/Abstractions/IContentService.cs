using HD.Station.Content.Core.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Content
{
    public interface IContentService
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

        IQueryable<ProductGroup> GetAllProductGroupsAsync();
        Task<ProductGroup> GetProductGroupAsync(Guid producerId);
        Task<OperationResult> CreateProductGroupAsync(ProductGroup producer);
        Task<OperationResult> DeleteProductGroupAsync(ProductGroup producer);
        Task<OperationResult> UpdateProductGroupAsync(ProductGroup producer);

        IQueryable<ContentType> GetAllContentTypesAsync();
        Task<ContentType> GetContentTypeAsync(Guid producerId);
        Task<OperationResult> CreateContentTypeAsync(ContentType producer);
        Task<OperationResult> DeleteContentTypeAsync(ContentType producer);
        Task<OperationResult> UpdateContentTypeAsync(ContentType producer);

        IQueryable<Register> GetAllRegistersAsync();
        Task<Register> GetRegisterAsync(Guid producerId);
        Task<OperationResult> CreateRegisterAsync(Register producer);
        Task<OperationResult> DeleteRegisterAsync(Register producer);
        Task<OperationResult> UpdateRegisterAsync(Register producer);

        IQueryable<Core.Data.Content> GetAllContentsAsync();
        Task<Core.Data.Content> GetContentAsync(Guid producerId);
        Task<OperationResult> CreateContentAsync(Core.Data.Content producer);
        Task<OperationResult> DeleteContentAsync(Core.Data.Content producer);
        Task<OperationResult> UpdateContentAsync(Core.Data.Content producer);
        #endregion
    }
}
