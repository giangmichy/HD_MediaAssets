using HD.Station.Content.Core.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Content
{
    public interface IContentService
    {  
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

        #region ContentDocument
        IQueryable<ContentDocument> GetAllContentDocumentsAsync();
        Task<OperationResult> CreateContentDocumentAsync(ContentDocument producer);
        #endregion

        Task<Core.Data.Content> FindByCodeAsync(string code);
        Task<bool> ExistCodeAsync(string code);

        #region Evidence
        IQueryable<Evidence> GetAllEvidencesAsync();
        Task<Evidence> GetEvidenceAsync(Guid producerId);
        #endregion

        #region Channel
        IQueryable<Channel> GetAllChannelsAsync();
        Task<Channel> GetChannelAsync(Guid producerId);
        #endregion

        #region ContentChannelLock
        IQueryable<ContentChannelLock> GetAllContentChannelLocksAsync();
        Task<ContentChannelLock> GetContentChannelLockAsync(Guid producerId);
        Task<OperationResult> CreateContentChannelLockAsync(ContentChannelLock producer);
        Task<OperationResult> DeleteContentChannelLockAsync(ContentChannelLock producer);
        Task<OperationResult> UpdateContentChannelLockAsync(ContentChannelLock producer);
        #endregion

        #region ContentTimeBandLock
        IQueryable<ContentTimeBandLock> GetAllContentTimeBandLocksAsync();
        Task<ContentTimeBandLock> GetContentTimeBandLockAsync(Guid producerId);
        Task<OperationResult> CreateContentTimeBandLockAsync(ContentTimeBandLock producer);
        Task<OperationResult> DeleteContentTimeBandLockAsync(ContentTimeBandLock producer);
        Task<OperationResult> UpdateContentTimeBandLockAsync(ContentTimeBandLock producer);
        #endregion

        #region TimeBand
        Task<TimeBand> GetTimeBandAsync(Guid producerId);
        IQueryable<TimeBand> GetAllTimeBandsAsync();
        #endregion

        #region ContentChannelLockTimeBandBaseNoLock
        Task<ContentChannelLockTimeBandBaseNoLock> GetContentChannelLockTimeBandBaseNoLockAsync(Guid producerId);
        Task<OperationResult> CreateContentChannelLockTimeBandBaseNoLockAsync(ContentChannelLockTimeBandBaseNoLock producer);
        Task<OperationResult> DeleteContentChannelLockTimeBandBaseNoLockAsync(ContentChannelLockTimeBandBaseNoLock producer);
        #endregion
        #endregion
    }
}
