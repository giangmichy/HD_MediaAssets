using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Content.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.IO;
using Dapper;

namespace HD.Station.Content.Services
{
    [Service(ServiceType = typeof(IContentService))]
    public class ContentService : IContentService
    {
        MediaAssetsDbContext DbContext;
        public ContentService(MediaAssetsDbContext dbContext)
        {
            DbContext = dbContext;
        }

        #region Content
        public IQueryable<Core.Data.Producer> GetAllProducersAsync()
        {
            try
            {
                return DbContext.Query<Producer>().Select(a => new Core.Data.Producer
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    ParentId = a.ParentId,
                    ParentName = a.ParentId == null ? "" : a.Parent.Name
                });
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        public async Task<Core.Data.Producer> GetProducerAsync(Guid producerId)
        {
            return await DbContext.Query<Producer>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.Producer
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    ParentId = a.ParentId
                }).FirstOrDefaultAsync();
        }
        public async Task<OperationResult> CreateProducerAsync(Core.Data.Producer producer)
        {
            try
            {
                DbContext.Add(new Producer
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    ParentId = producer.ParentId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdateProducerAsync(Core.Data.Producer producer)
        {
            try
            {
                DbContext.Update(new Producer
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    ParentId = producer.ParentId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> DeleteProducerAsync(Core.Data.Producer producer)
        {
            try
            {
                DbContext.Remove(new Producer
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    ParentId = producer.ParentId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public IQueryable<Core.Data.Register> GetAllRegistersAsync()
        {
            return DbContext.Query<Register>().Select(a => new Core.Data.Register
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                Code = a.Code
            });
        }
        public async Task<Core.Data.Register> GetRegisterAsync(Guid producerId)
        {
            return await DbContext.Query<Register>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.Register
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description
                }).FirstOrDefaultAsync();
        }
        public async Task<OperationResult> CreateRegisterAsync(Core.Data.Register producer)
        {
            try
            {
                DbContext.Add(new Register
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdateRegisterAsync(Core.Data.Register producer)
        {
            try
            {
                DbContext.Update(new Register
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> DeleteRegisterAsync(Core.Data.Register producer)
        {
            try
            {
                DbContext.Remove(new Register
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public IQueryable<Core.Data.ProductGroup> GetAllProductGroupsAsync()
        {
            return DbContext.Query<ProductGroup>().Select(a => new Core.Data.ProductGroup
            {
                Id = a.Id,
                Name = a.Name,
                Code = a.Code,
                Description = a.Description,
                ParentId = a.ParentId,
                ParentName = a.ParentId == null ? "" : a.Parent.Name
            });
        }
        public async Task<Core.Data.ProductGroup> GetProductGroupAsync(Guid producerId)
        {
            return await DbContext.Query<ProductGroup>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.ProductGroup
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    ParentId = a.ParentId
                }).FirstOrDefaultAsync();
        }
        public async Task<OperationResult> CreateProductGroupAsync(Core.Data.ProductGroup producer)
        {
            try
            {
                DbContext.Add(new ProductGroup
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    ParentId = producer.ParentId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdateProductGroupAsync(Core.Data.ProductGroup producer)
        {
            try
            {
                DbContext.Update(new ProductGroup
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    ParentId = producer.ParentId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> DeleteProductGroupAsync(Core.Data.ProductGroup producer)
        {
            try
            {
                DbContext.Remove(new ProductGroup
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    ParentId = producer.ParentId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public IQueryable<Core.Data.Content> GetAllContentsAsync()
        {
            return DbContext.Query<Data.Content>().Select(a => new Core.Data.Content
            {
                Id = a.Id,
                ProducerId = a.ProducerId,
                ProducerName = a.Producer.Name,
                ProductName = a.ProductName
            });
        }
        public async Task<Core.Data.Content> GetContentAsync(Guid producerId)
        {
            return await DbContext.Query<Data.Content>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.Content
                {
                    Id = a.Id,
                    Code = a.Code,
                    ProductName = a.ProductName,
                    ProducerId = a.ProducerId,
                    RegisterId = a.RegisterId,
                    ProductGroupId = a.ProductGroupId,
                    Approve = a.Approve,
                    CreateTime = a.CreateTime,
                    ApproveEndDate = a.ApproveEndDate,
                    BlockDuration = a.BlockDuration,
                    EndDate = a.EndDate,
                    ProductModel = a.ProductModel,
                    Text = a.Text,
                    TypeId = a.TypeId
                }).FirstOrDefaultAsync();
        }
        public async Task<OperationResult> CreateContentAsync(Core.Data.Content producer)
        {
            try
            {
                DbContext.Add(new Data.Content
                {
                    Id = producer.Id,
                    Code = producer.Code,
                    ProductName = producer.ProductName,
                    ProducerId = producer.ProducerId,
                    RegisterId = producer.RegisterId,
                    ProductGroupId = producer.ProductGroupId,
                    Approve = producer.Approve,
                    CreateTime = producer.CreateTime,
                    ApproveEndDate = producer.ApproveEndDate,
                    BlockDuration = producer.BlockDuration,
                    EndDate = producer.EndDate,
                    ProductModel = producer.ProductModel,
                    Text = producer.Text,
                    TypeId = producer.TypeId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdateContentAsync(Core.Data.Content producer)
        {
            try
            {
                DbContext.Update(new Data.Content
                {
                    Id = producer.Id,
                    Code = producer.Code,
                    ProductName = producer.ProductName,
                    ProducerId = producer.ProducerId,
                    RegisterId = producer.RegisterId,
                    ProductGroupId = producer.ProductGroupId,
                    Approve = producer.Approve,
                    CreateTime = producer.CreateTime,
                    ApproveEndDate = producer.ApproveEndDate,
                    BlockDuration = producer.BlockDuration,
                    EndDate = producer.EndDate,
                    ProductModel = producer.ProductModel,
                    Text = producer.Text,
                    TypeId = producer.TypeId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> DeleteContentAsync(Core.Data.Content producer)
        {
            try
            {
                DbContext.Remove(new Data.Content
                {
                    Id = producer.Id,
                    Code = producer.Code,
                    ProductName = producer.ProductName,
                    ProducerId = producer.ProducerId,
                    RegisterId = producer.RegisterId,
                    ProductGroupId = producer.ProductGroupId,
                    Approve = producer.Approve,
                    CreateTime = producer.CreateTime,
                    ApproveEndDate = producer.ApproveEndDate,
                    BlockDuration = producer.BlockDuration,
                    EndDate = producer.EndDate,
                    ProductModel = producer.ProductModel,
                    Text = producer.Text,
                    TypeId = producer.TypeId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        #region ContentType
        public IQueryable<Core.Data.ContentType> GetAllContentTypesAsync()
        {
            return DbContext.Query<ContentType>().Select(a => new Core.Data.ContentType
            {
                Id = a.Id,
                Name = a.Name,
                Description = a.Description,
                Index = a.Index,
                IsBroadcast = a.IsBroadcast,
                IsIndexing = a.IsIndexing,
                FileTypeId = a.FileTypeId
            });
        }
        public async Task<Core.Data.ContentType> GetContentTypeAsync(Guid producerId)
        {
            return await DbContext.Query<ContentType>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.ContentType
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    Index = a.Index,
                    IsBroadcast = a.IsBroadcast,
                    IsIndexing = a.IsIndexing
                }).FirstOrDefaultAsync();
        }
        public async Task<OperationResult> CreateContentTypeAsync(Core.Data.ContentType producer)
        {
            try
            {
                DbContext.Add(new ContentType
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    IsIndexing = producer.IsIndexing,
                    IsBroadcast = producer.IsBroadcast,
                    Index = producer.Index

                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdateContentTypeAsync(Core.Data.ContentType producer)
        {
            try
            {
                DbContext.Update(new ContentType
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    IsIndexing = producer.IsIndexing,
                    IsBroadcast = producer.IsBroadcast,
                    Index = producer.Index
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> DeleteContentTypeAsync(Core.Data.ContentType producer)
        {
            try
            {
                DbContext.Remove(new ContentType
                {
                    Id = producer.Id,
                    Name = producer.Name,
                    Description = producer.Description,
                    IsIndexing = producer.IsIndexing,
                    IsBroadcast = producer.IsBroadcast,
                    Index = producer.Index
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        #endregion

        #region ContentDocument
        public IQueryable<Core.Data.ContentDocument> GetAllContentDocumentsAsync()
        {
            return DbContext.Query<ContentDocument>().Select(a => new Core.Data.ContentDocument
            {
                Id = a.Id,
                ContentId = a.ContentId,
                Approve = a.Approve,
                ApproveNote = a.ApproveNote,
                AssetId = a.AssetId,
                TypeId = a.TypeId,
                Asset = new Core.Data.Asset
                {
                    Id = a.Asset.Id,
                    Name = a.Asset.Name,
                    ContentId = a.Asset.ContentId
                }
            });
        }

        public async Task<OperationResult> CreateContentDocumentAsync(Core.Data.ContentDocument producer)
        {
            try
            {
                DbContext.Add(new ContentDocument
                {
                    Approve = producer.Approve,
                    ApproveNote = producer.ApproveNote,
                    AssetId = producer.AssetId,
                    ContentId = producer.ContentId,
                    TypeId = producer.TypeId

                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public Task<Core.Data.Content> FindByCodeAsync(string code)
        {
            var result = DbContext.Query<Data.Content>().Where(s => s.Code == code).Select(a => new Core.Data.Content
            {
                ProductName = a.ProductName,
                ProducerName = a.ProducerId == null ? "" : a.Producer.Name,
                Code = a.Code,
                Approve = a.Approve,
                ApproveEndDate = a.ApproveEndDate,
                BlockDuration = a.BlockDuration,
                CreateTime = a.CreateTime,
                EndDate = a.EndDate,
                Id = a.Id,
                LastProductModel = a.LastProductModel,
                LastProductModelName = a.LastProductModel == null ? "" : a.LastProductModelNavigation.ProductModel,
                ProducerId = a.ProducerId,
                ProductGroupId = a.ProductGroupId,
                ProductGroupName = a.ProductGroupId == null ? "" : a.ProductGroup.Name,
                ProductModel = a.ProductModel,
                RegisterId = a.RegisterId,
                RegisterName = a.RegisterId == null ? "" : a.Register.Name,
                Text = a.Text,
                TypeId = a.TypeId,
                TypeName = a.TypeId == null ? "" : a.Type.Name

            }).FirstOrDefaultAsync();
            return result;
        }
        public async Task<bool> ExistCodeAsync(string code)
        {
            var result = await DbContext.Query<Data.Content>()
                .AnyAsync(s => s.Code == code);

            return result;
        }
        #endregion

        #region Channel
        public IQueryable<Core.Data.Channel> GetAllChannelsAsync()
        {
            return DbContext.Query<Channel>().Select(a => new Core.Data.Channel
            {
                Id = a.Id,
                TimeBandBaseName = a.TimeBandBase.Name,
                TimeBandBaseDescription = a.TimeBandBase.Description,
                TimeBandBaseParentId = a.TimeBandBase.ParentId
            });
        }
        public async Task<Core.Data.Channel> GetChannelAsync(Guid producerId)
        {
            return await DbContext.Query<Channel>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.Channel
                {
                    Id = a.Id,
                    TimeBandBaseName = a.TimeBandBase.Name,
                    TimeBandBaseDescription = a.TimeBandBase.Description,
                    TimeBandBaseParentId = a.TimeBandBase.ParentId
                }).FirstOrDefaultAsync();
        }
        #endregion

        #region Evidence
        public IQueryable<Core.Data.Evidence> GetAllEvidencesAsync()
        {
            return DbContext.Query<Evidence>().Select(a => new Core.Data.Evidence
            {
                Id = a.Id,
                AssetId = a.AssetId,
                AssetName = a.Asset.Name,
                AssetTypeId = (Guid)a.Asset.AssetTypeId,
                FileName = a.Asset.FileName,
                RecordTime = a.RecordTime,
                ChannelId = a.ChannelId

            });
        }
        public async Task<Core.Data.Evidence> GetEvidenceAsync(Guid producerId)
        {
            return await DbContext.Query<Evidence>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.Evidence
                {
                    Id = a.Id,
                    AssetId = a.AssetId,
                    AssetName = a.Asset.Name,
                    FileName = a.Asset.FileName,
                    RecordTime = a.RecordTime,
                    ChannelId = a.ChannelId
                }).FirstOrDefaultAsync();
        }
        #endregion

        #region ContentChannelLock
        public IQueryable<Core.Data.ContentChannelLock> GetAllContentChannelLocksAsync()
        {
            return DbContext.Query<ContentChannelLock>().Select(a => new Core.Data.ContentChannelLock
            {
                Id = a.Id,
                ContentId = a.ContentId,
                ChannelId = a.ChannelId,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                LstTimeBandBaseNoLockId = a.ContentChannelLockTimeBandBaseNoLocks.Select(b => b.TimeBandBaseId).ToList(),
                LstTimeBandBaseNoLockName = a.ContentChannelLockTimeBandBaseNoLocks.Select(b => GetTimeBandAsync(b.TimeBandBaseId).Result.TimeBandName).ToList()
            });
        }
        public async Task<Core.Data.ContentChannelLock> GetContentChannelLockAsync(Guid producerId)
        {
            return await DbContext.Query<ContentChannelLock>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.ContentChannelLock
                {
                    Id = a.Id,
                    ContentId = a.ContentId,
                    ChannelId = a.ChannelId,
                    StartDate = a.StartDate,
                    EndDate = a.EndDate,
                    LstTimeBandBaseNoLockId = a.ContentChannelLockTimeBandBaseNoLocks.Select(b => b.TimeBandBaseId).ToList(),
                    LstTimeBandBaseNoLockName = a.ContentChannelLockTimeBandBaseNoLocks.Select(b => GetTimeBandAsync(b.TimeBandBaseId).Result.TimeBandName).ToList()
                }).FirstOrDefaultAsync();
        }
        public async Task<OperationResult> CreateContentChannelLockAsync(Core.Data.ContentChannelLock contentChannelLock)
        {
            try
            {
                var lstTimebandNoLock = new List<ContentChannelLockTimeBandBaseNoLock>();
                if (contentChannelLock.LstTimeBandBaseNoLockId != null)
                    foreach (var temp in contentChannelLock.LstTimeBandBaseNoLockId)
                    {
                        lstTimebandNoLock.Add(new ContentChannelLockTimeBandBaseNoLock
                        {
                            TimeBandBaseId = temp
                        });
                    }
                DbContext.Add(new ContentChannelLock
                {
                    ChannelId = contentChannelLock.ChannelId,
                    ContentId = contentChannelLock.ContentId,
                    StartDate = contentChannelLock.StartDate,
                    EndDate = contentChannelLock.EndDate,
                    ContentChannelLockTimeBandBaseNoLocks = lstTimebandNoLock

                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdateContentChannelLockAsync(Core.Data.ContentChannelLock producer)
        {
            try
            {
                DbContext.Update(new ContentChannelLock
                {
                    Id = producer.Id,
                    ContentId = producer.ContentId,
                    ChannelId = producer.ChannelId,
                    EndDate = producer.EndDate,
                    StartDate = producer.StartDate
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> DeleteContentChannelLockAsync(Core.Data.ContentChannelLock producer)
        {
            try
            {
                DbContext.Remove(new ContentChannelLock
                {
                    Id = producer.Id,
                    ChannelId = producer.ChannelId,
                    ContentId = producer.ContentId,
                    StartDate = producer.StartDate,
                    EndDate = producer.EndDate
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        #endregion

        #region ContentTimeBandLock
        public IQueryable<Core.Data.ContentTimeBandLock> GetAllContentTimeBandLocksAsync()
        {
            return DbContext.Query<ContentTimeBandLock>().Select(a => new Core.Data.ContentTimeBandLock
            {
                Id = a.Id,
                ContentId = a.ContentId,
                TimeBandId = a.TimeBandId,
                StartDate = a.StartDate,
                EndDate = a.EndDate,
                TimeBandName = a.TimeBand.TimeBandName
            });
        }
        public async Task<Core.Data.ContentTimeBandLock> GetContentTimeBandLockAsync(Guid producerId)
        {
            return await DbContext.Query<ContentTimeBandLock>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.ContentTimeBandLock
                {
                    Id = a.Id,
                    ContentId = a.ContentId,
                    TimeBandId = a.TimeBandId,
                    StartDate = a.StartDate,
                    EndDate = a.EndDate,
                    TimeBandName = a.TimeBand.TimeBandName

                }).FirstOrDefaultAsync();
        }
        public async Task<OperationResult> CreateContentTimeBandLockAsync(Core.Data.ContentTimeBandLock contentChannelLock)
        {
            try
            {
                DbContext.Add(new ContentTimeBandLock
                {
                    TimeBandId = contentChannelLock.TimeBandId,
                    ContentId = contentChannelLock.ContentId,
                    StartDate = contentChannelLock.StartDate,
                    EndDate = contentChannelLock.EndDate
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdateContentTimeBandLockAsync(Core.Data.ContentTimeBandLock producer)
        {
            try
            {
                DbContext.Update(new ContentTimeBandLock
                {
                    Id = producer.Id,
                    ContentId = producer.ContentId,
                    TimeBandId = producer.TimeBandId,
                    EndDate = producer.EndDate,
                    StartDate = producer.StartDate
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> DeleteContentTimeBandLockAsync(Core.Data.ContentTimeBandLock producer)
        {
            try
            {
                DbContext.Remove(new ContentTimeBandLock
                {
                    Id = producer.Id,
                    TimeBandId = producer.TimeBandId,
                    ContentId = producer.ContentId,
                    StartDate = producer.StartDate,
                    EndDate = producer.EndDate
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        #endregion

        #region ContentChannelLockTimeBandBaseNoLock
        public async Task<Core.Data.ContentChannelLockTimeBandBaseNoLock> GetContentChannelLockTimeBandBaseNoLockAsync(Guid producerId)
        {
            return await DbContext.Query<ContentChannelLockTimeBandBaseNoLock>()
                .Where(a => a.LockId == producerId)
                .Select(a => new Core.Data.ContentChannelLockTimeBandBaseNoLock
                {
                    LockId = a.LockId,
                    TimeBandBaseId = a.TimeBandBaseId
                }).FirstOrDefaultAsync();
        }
        public async Task<OperationResult> CreateContentChannelLockTimeBandBaseNoLockAsync(Core.Data.ContentChannelLockTimeBandBaseNoLock contentChannelLock)
        {
            try
            {
                DbContext.Add(new ContentChannelLockTimeBandBaseNoLock
                {
                    LockId = contentChannelLock.LockId,
                    TimeBandBaseId = contentChannelLock.TimeBandBaseId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> UpdateContentChannelLockTimeBandBaseNoLockAsync(Core.Data.ContentChannelLockTimeBandBaseNoLock producer)
        {
            try
            {
                DbContext.Update(new ContentChannelLockTimeBandBaseNoLock
                {
                    LockId = producer.LockId,
                    TimeBandBaseId = producer.TimeBandBaseId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<OperationResult> DeleteContentChannelLockTimeBandBaseNoLockAsync(Core.Data.ContentChannelLockTimeBandBaseNoLock producer)
        {
            try
            {
                DbContext.Remove(new ContentChannelLockTimeBandBaseNoLock
                {
                    LockId = producer.LockId,
                    TimeBandBaseId = producer.TimeBandBaseId
                });
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        #endregion

        #region Timeband
        public async Task<Core.Data.TimeBand> GetTimeBandAsync(Guid producerId)
        {
            return await DbContext.Query<TimeBand>()
                .Where(a => a.Id == producerId)
                .Select(a => new Core.Data.TimeBand
                {
                    Id = a.Id,
                    TimeBandName = a.TimeBandName
                }).FirstOrDefaultAsync();
        }
        public IQueryable<Core.Data.TimeBand> GetAllTimeBandsAsync()
        {
            return DbContext.Query<TimeBand>()
                .Select(a => new Core.Data.TimeBand
                {
                    Id = a.Id,
                    TimeBandName = a.TimeBandName
                });
        }
        #endregion
        #endregion
    }
}
