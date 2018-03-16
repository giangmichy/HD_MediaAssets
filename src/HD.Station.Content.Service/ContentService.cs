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
        #region Genaral
        public async Task<Core.Data.AssetType> GetDocsAssetTypeAsync()
        {
            return await DbContext.Query<AssetType>()
                .Where(a => a.Name.ToLower() == "docs")
                .Select(a => new Core.Data.AssetType
                {
                    Id = a.Id,
                    Name = a.Name,
                    DefaultPath = a.DefaultPath,
                    Description = a.Description
                })
                .FirstOrDefaultAsync();
        }
        public async Task<List<Core.Data.AssetType>> LstMainAssetTypeAsync()
        {
            return await DbContext.Query<AssetType>()
                .Where(a => a.Name.ToLower() != "web")
                .Select(a => new Core.Data.AssetType
                {
                    Id = a.Id,
                    Name = a.Name,
                    DefaultPath = a.DefaultPath,
                    Description = a.Description
                })
                .ToListAsync();
        }
        public async Task<Core.Data.AssetType> GetPreviewAssetTypeAsync()
        {
            return await DbContext.Query<AssetType>()
                .Where(a => a.Name.ToLower() == "web")
                .Select(a => new Core.Data.AssetType
                {
                    Id = a.Id,
                    Name = a.Name,
                    DefaultPath = a.DefaultPath,
                    Description = a.Description
                })
                .FirstOrDefaultAsync();
        }

        #endregion
        #region By assetId
        public async Task<Core.Data.MediaAsset> GetMediaAssetAsync(Guid assetId)
        {
            try
            {
                var asset = await DbContext.Query<Asset>().Where(a => a.Id == assetId).FirstOrDefaultAsync();
                var mediaAsset = await DbContext.Query<MediaAsset>().Where(b => b.Id == asset.MediaAssetId).FirstOrDefaultAsync();
                return new Core.Data.MediaAsset
                {
                    Id = mediaAsset.Id,
                    Duration = mediaAsset.Duration,
                    Timecode = mediaAsset.Timecode,
                    FramerateDemoniator = mediaAsset.FramerateDemoniator,
                    FramerateNumerator = mediaAsset.FramerateNumerator,
                    ContainerFormat = mediaAsset.ContainerFormat,
                    MarkIn = mediaAsset.MarkIn,
                    MarkOut = mediaAsset.MarkOut,
                    Content = mediaAsset.Content
                };

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public async Task<List<string>> LstDocsUrlAsync(Guid assetId)
        {
            var previewFileType = await GetDocsAssetTypeAsync();
            if (previewFileType == null)
            {
                throw new Exception("Docs asset type not configured");
            }
            var previewAssetId = await DbContext.Query<Asset>()
                .Where(a => a.Id == assetId && a.AssetTypeId == previewFileType.Id)
                .Select(a => a.Id)
                .FirstOrDefaultAsync();
            if (previewAssetId == Guid.Empty)
            {
                return new List<string>();
            }
            var lstAssetLocator = await DbContext.Query<AssetLocator>()
                .Where(a => a.AssetId == previewAssetId)
                .ToListAsync();
            var lstStorageLocationId = lstAssetLocator
                .Select(a => a.StorageLocationId)
                .ToList();
            var lstStorageLocationAccess = await DbContext.Query<StorageLocationAccess>()
                .Where(s => lstStorageLocationId.Contains(s.StorageLocationId) && s.AccessType == AccessType.VirtualDirectory)
                .ToListAsync();
            return lstAssetLocator.Select(
                al => Path.Combine(lstStorageLocationAccess.Where(l => l.StorageLocationId == al.StorageLocationId).Select(l => l.Path).FirstOrDefault(), previewFileType.DefaultPath, al.Path)
                ).ToList()
                ;
        }
        public async Task<List<string>> LstPreviewUrlAsync(Guid assetId)
        {
            var previewFileType = await GetPreviewAssetTypeAsync();
            if (previewFileType == null)
            {
                throw new Exception("Preview asset type not configured");
            }
            var previewAssetId = await DbContext.Query<Asset>()
                .Where(a => a.ReferenceAssetId == assetId && a.AssetTypeId == previewFileType.Id)
                .Select(a => a.Id)
                .FirstOrDefaultAsync();
            if (previewAssetId == Guid.Empty)
            {
                return new List<string>();
            }
            var lstAssetLocator = await DbContext.Query<AssetLocator>()
                .Where(a => a.AssetId == previewAssetId)
                .ToListAsync();
            var lstStorageLocationId = lstAssetLocator
                .Select(a => a.StorageLocationId)
                .ToList();
            var lstStorageLocationAccess = await DbContext.Query<StorageLocationAccess>()
                .Where(s => lstStorageLocationId.Contains(s.StorageLocationId) && s.AccessType == AccessType.VirtualDirectory)
                .ToListAsync();
            return lstAssetLocator.Select(
                al => Path.Combine(lstStorageLocationAccess.Where(l => l.StorageLocationId == al.StorageLocationId).Select(l => l.Path).FirstOrDefault(), previewFileType.DefaultPath, al.Path)
                ).ToList()
                ;
        }
        public async Task<List<Core.Data.AssetPart>> LstAssetPartByAssetId(Guid assetId)
        {
            try
            {
                var result = await DbContext.Query<Asset>()
                    .Where(a => a.Id == assetId || a.ReferenceAssetId == assetId)
                    .Include(a => a.AssetType)
                    .ToListAsync();
                var mainAsset = result.Where(a => a.Id == assetId).FirstOrDefault();
                //TODO: need review sequence conditions
                var isSequence = result.Count(a => a.AssetTypeId == mainAsset.AssetTypeId) == result.Count;

                return result.Select(a => new Core.Data.AssetPart
                {
                    Id = a.Id,
                    Name = a.Name,
                    ContentId = a.ContentId,
                    AssetTypeId = a.AssetTypeId,
                    AssetType = a.AssetType,
                    PackageSize = a.PackageSize,
                    UploadedDate = a.UploadedDate,
                    IsActivated = CheckAssetIsActivated((Guid)a.ContentId, a.Id),
                    Status = a.Status,
                    ReferenceAssetId = (Guid)a.ReferenceAssetId,
                    ReferenceIndex = (int)a.ReferenceIndex,
                    ReferenceStartByteOffset = (long)a.ReferenceStartByteOffset,
                    IsSequence = isSequence
                }).ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public bool CheckAssetIsActivated(Guid contentId, Guid assetId)
        {
            return DbContext.Query<ContentActiveAsset>().Any(a => a.Id == contentId && a.ActiveAssetId == assetId);
        }

        public async Task<List<string>> LstUncPathAsync(Guid assetId)
        {
            var asset = await DbContext.Query<Asset>()
                .Include(a => a.AssetType)
                .Where(a => a.Id == assetId).FirstOrDefaultAsync();
            var lstAssetLocator = await DbContext.Query<AssetLocator>()
                .Where(a => a.AssetId == assetId)
                .ToListAsync();
            var lstStorageLocationId = lstAssetLocator
                .Select(a => a.StorageLocationId)
                .ToList();
            var lstStorageLocationAccess = await DbContext.Query<StorageLocationAccess>()
                .Where(s => lstStorageLocationId.Contains(s.StorageLocationId) && s.AccessType == AccessType.Unc)
                .ToListAsync();
            return lstAssetLocator.Select(
                al => Path.Combine(lstStorageLocationAccess.Where(l => l.StorageLocationId == al.StorageLocationId).Select(l => l.Path).FirstOrDefault(), asset.AssetType.DefaultPath, al.Path)
                ).ToList()
                ;
        }

        public async Task<Core.Data.Asset> GetAssetWithLocationAsync(Guid assetId)
        {
            try
            {
                var asset = await DbContext.Query<Asset>()
                    .Include(a => a.AssetType)
                    .Where(a => a.Id == assetId).FirstOrDefaultAsync();
                var lstAssetLocator = await DbContext.Query<AssetLocator>()
                    .Include(a => a.StorageLocation)
                    .Where(a => a.AssetId == assetId).ToListAsync();
                var lstLocationAccess = await DbContext.Query<StorageLocationAccess>()
                    .Include(sla => sla.StorageLocation)
                    .Where(sla => lstAssetLocator.Select(al => al.StorageLocationId).Contains(sla.StorageLocation.Id))
                    .ToListAsync();

                return new Core.Data.Asset()
                {
                    Id = asset.Id,
                    Name = asset.Name,
                    ContentId = asset.ContentId,
                    AssetTypeId = asset.AssetTypeId,
                    AssetType = asset.AssetType,
                    PackageSize = asset.PackageSize,
                    UploadedDate = asset.UploadedDate,
                    AssetLocators = lstLocationAccess.Select(a =>
                    {
                        var l = lstAssetLocator.Where(l1 => l1.AssetId == asset.Id).FirstOrDefault();
                        if (l != null)
                        {
                            var al = new Core.Data.AssetLocator
                            {
                                Id = l.Id,
                                AssetId = l.AssetId,
                                MimeType = l.ContainerMimeType,
                                Path = l.Path,
                                StorageLocation = new Core.Data.StorageLocation
                                {
                                    Id = l.StorageLocation.Id,
                                    Name = l.StorageLocation.Name,
                                    Description = l.StorageLocation.Description,
                                    StorageType = l.StorageLocation.StorageType
                                },
                                StorageLocationAccess = new Core.Data.LocationAccess
                                {

                                }
                            };
                            return al;
                        }
                        return null;
                    }).ToList()
                };

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        ILocationInfo FromLocationAccess(StorageLocationAccess access)
        {
            if (access.AccessType == AccessType.Ftp)
            {
                return new Core.Data.FtpLocationAccess
                {
                    Id = access.Id,
                    Name = access.Name,
                    Host = access.Host,
                    Port = access.Port ?? 21,
                    Identity = access.Identity,
                    Password = access.Password,
                    Path = access.Path,
                    Readable = access.Readable,
                    Writeable = access.Writeable
                };
            }
            return new Core.Data.LocationAccess
            {
                Id = access.Id,
                Name = access.Name,
                AccessType = access.AccessType,
                Path = access.Path,
                Readable = access.Readable,
                Writeable = access.Writeable
            };
        }

        #endregion
        #region By externalId, assetTypeId
        public async Task<List<Core.Data.Asset>> LstAssetByTypeIdAsync(Guid externalId, Guid assetTypeId)
        {
            if (externalId == Guid.Empty || assetTypeId == Guid.Empty)
            {
                throw new Exception("The guid parameters cannot be empty");
            }
            var lstActivatedAsset = await DbContext.Query<ContentActiveAsset>()
                .Where(a => a.ContentId == externalId && a.AssetTypeId == assetTypeId)
                .ToListAsync();
            var lstActivatedAssetId = lstActivatedAsset.Select(a => a.ActiveAssetId);
            List<Core.Data.Asset> rs = await DbContext.Query<Asset>()
                .Where(a => a.ContentId == externalId && a.AssetTypeId == assetTypeId && a.Status != MediaStatus.Invalid)
                .Select(a => new Core.Data.Asset()
                {
                    Id = a.Id,
                    AssetTypeId = a.AssetTypeId,
                    Name = a.Name,
                    UploadedDate = a.UploadedDate,
                    IsActivated = lstActivatedAssetId.Contains(a.Id),
                    Status = a.Status
                })
                .ToListAsync();
            if (rs.Count > 0 && rs.Count(a => a.IsActivated) > 1)
            {
                try
                {
                    foreach (var activated in lstActivatedAsset)
                    {
                        DbContext.Remove(activated);
                    }
                    var latest = rs.OrderByDescending(a => a.UploadedDate).FirstOrDefault();
                    var contentActiveAsset = new ContentActiveAsset()
                    {
                        ActiveAssetId = latest.Id,
                        ContentId = externalId,
                        AssetTypeId = latest.AssetTypeId ?? Guid.Empty
                    };
                    DbContext.Add(contentActiveAsset);
                    await DbContext.SaveChangesAsync();

                    for (var i = 0; i < rs.Count; i++)
                    {
                        rs[i].IsActivated = rs[i].Id == latest.Id;
                    }

                }
                catch (Exception ex)
                {

                }
            }

            return rs;
        }
        public async Task<List<Core.Data.StorageLocation>> LstStorageLocationAsync(Guid assetTypeId)
        {
            try
            {
                return await DbContext.Query<StorageLocation>().Where(a => a.AssetTypeId == assetTypeId)
                    .Select(a => new Core.Data.StorageLocation
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Description = a.Description,
                        StorageType = a.StorageType
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
        #region Change data
        public async Task<OperationResult> ActiveAssetAsync(Core.Data.Asset asset)
        {
            try
            {
                var lstActiveAsset = DbContext.Query<ContentActiveAsset>()
                                   .Where(a => a.ContentId == asset.ContentId
                                   && a.AssetTypeId == asset.AssetTypeId);

                foreach (var al in lstActiveAsset.Where(a => a.ActiveAssetId != asset.Id))
                {
                    DbContext.Remove(al);
                }
                if (!lstActiveAsset.Any(a => a.ActiveAssetId == asset.Id)
                    && asset.ContentId != null && asset.AssetTypeId != null)
                {
                    DbContext.Add(new ContentActiveAsset
                    {
                        ContentId = (Guid)asset.ContentId,
                        ActiveAssetId = asset.Id,
                        AssetTypeId = (Guid)asset.AssetTypeId
                    });
                }
                await DbContext.SaveChangesAsync();
                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }

        public async Task AddAssetAsync(Core.Data.Asset asset)
        {
            try
            {
                var entry = DbContext.Add(new Asset
                {
                    Name = asset.Name,
                    ContentId = asset.ContentId,
                    AssetTypeId = asset.AssetTypeId,
                    PackageSize = asset.PackageSize,
                    UploadedDate = asset.UploadedDate,
                    FileName = asset.FileName,
                    Status = asset.Status
                });
                await DbContext.SaveChangesAsync();
                asset.Id = entry.Entity.Id;
                var changed = false;
                foreach (var al in asset.AssetLocators)
                {
                    if (al.StorageLocation != null)
                    {
                        DbContext.Add(new Data.AssetLocator
                        {
                            AssetId = asset.Id,
                            ContainerMimeType = asset.MimeType,
                            StorageLocationId = al.StorageLocation.Id,
                            Path = asset.FileName
                        });
                        changed = true;
                    }
                }
                if (changed)
                    await DbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task AddAssetReferenceAsync(List<Core.Data.AssetPart> lstAssetPart)
        {
            try
            {
                foreach (var asset in lstAssetPart)
                {
                    var entry = DbContext.Add(new Asset
                    {
                        Name = asset.Name,
                        ContentId = asset.ContentId,
                        AssetTypeId = asset.AssetTypeId,
                        PackageSize = asset.PackageSize,
                        UploadedDate = asset.UploadedDate,
                        FileName = asset.FileName,
                        Status = asset.Status
                    });
                    foreach (var al in asset.AssetLocators)
                    {
                        if (al.StorageLocation != null)
                        {
                            DbContext.Add(new Data.AssetLocator
                            {
                                AssetId = asset.Id,
                                ContainerMimeType = asset.MimeType,
                                StorageLocationId = al.StorageLocation.Id,
                                Path = asset.FileName
                            });
                        }
                    }
                }
                await DbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public async Task SetAssetReferenceAsync(List<Core.Data.AssetPart> lstAssetPart, Guid assetTypeId)
        {
            var assetId = lstAssetPart.Select(a => a.ReferenceAssetId).FirstOrDefault();
            var assetType = lstAssetPart.Select(a => a.AssetTypeId).FirstOrDefault();
            if (assetId != Guid.Empty)
            {
                try
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@referenceAssetId", assetId);
                    parameters.Add("@assetTypeId", assetTypeId);
                    await SqlMapper.ExecuteAsync(DbContext.Database.GetDbConnection(),
                       @"[MediaAssets].[CleanReferenceAssets] @referenceAssetId , @assetTypeId",
                       parameters
                       );
                    foreach (var asset in lstAssetPart)
                    {
                        if (assetTypeId == Guid.Empty || asset.AssetTypeId == assetTypeId)
                        {
                            var entry = DbContext.Add(new Asset
                            {
                                Name = asset.Name,
                                ContentId = asset.ContentId,
                                AssetTypeId = asset.AssetTypeId,
                                PackageSize = asset.PackageSize,
                                UploadedDate = asset.UploadedDate,
                                FileName = asset.FileName,
                                Status = asset.Status,
                                ReferenceAssetId = asset.ReferenceAssetId,
                                ReferenceIndex = asset.ReferenceIndex,
                                ReferenceStartByteOffset = asset.ReferenceStartByteOffset
                            });
                            foreach (var al in asset.AssetLocators)
                            {
                                if (al.StorageLocation != null)
                                {
                                    DbContext.Add(new Data.AssetLocator
                                    {
                                        AssetId = asset.Id,
                                        ContainerMimeType = asset.MimeType,
                                        StorageLocationId = al.StorageLocation.Id,
                                        Path = asset.FileName
                                    });
                                }
                            }
                        }
                    }
                    await DbContext.SaveChangesAsync();

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
        public async Task AddMediaAssetAsync(Core.Data.MediaAsset mediaAsset, Guid assetId)
        {
            try
            {
                var asset = await DbContext.Query<Asset>()
                    .Where(a => a.Id == assetId)
                    .Include(a => a.MediaAsset)
                    .FirstOrDefaultAsync();
                if (asset.MediaAsset != null)
                {
                    DbContext.Remove(asset.MediaAsset);
                }
                var ma = mediaAsset as MediaAsset;
                if (ma != null)
                    DbContext.Add(ma);
                await DbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
        #region Storage
        public async Task<Core.Data.StorageLocation> GetStorageLocationAsync(Guid storageLocationId)
        {
            try
            {
                var storage = await DbContext.Query<StorageLocation>().Where(a => a.Id == storageLocationId).FirstOrDefaultAsync();
                return new Core.Data.StorageLocation
                {
                    Id = storage.Id,
                    Name = storage.Name,
                    Description = storage.Description,
                    StorageType = storage.StorageType
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<IEnumerable<ILocationInfo>> LstLocationsAccessAsync(Guid storageLocationId)
        {
            return await DbContext.Query<StorageLocationAccess>()
                .Where(sla => sla.StorageLocationId == storageLocationId)
                .Select(sla => FromLocationAccess(sla))
                .ToListAsync();

        }

        #endregion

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
    }
}
