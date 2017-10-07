using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using HD.MediaAssets.Web.Storage.Models;
using HD.MediaAssets.Web.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Features.Manage.MAM.Services
{
    public class StorageBussiness
    {
        private IStorageService _storageService;
        private IStorageLocationService _storageLocationService;
        private IStorageLocationAccessService _storageLocationAccessService;
        private IStorageLocationAccessZoneService _storageLocationAccessZoneService;
        private IStorageLocationAccessTypeService _storageLocationAccessTypeService;
        private readonly IHostingEnvironment _hostingEnvironment;
        private IAssetTypeService _assetTypeService;
        private IMineTypeService _mineTypeService;
        private IAcessZoneService _acessZoneService;
        private IAssetLocatorService _assetLocatorService;
        public StorageBussiness(IStorageService storageService, IStorageLocationService locationService, IStorageLocationAccessService storageLocationAccessService, IStorageLocationAccessZoneService locationAccessZoneService,
            IHostingEnvironment hostingEnvironment, IAssetTypeService assetTypeService, IMineTypeService mineTypeService, IAcessZoneService originService, IAssetLocatorService assetLocatorService, IStorageLocationAccessTypeService storageLocationAccessTypeService)
        {
            _storageService = storageService;
            _storageLocationService = locationService;
            _storageLocationAccessService = storageLocationAccessService;
            _storageLocationAccessZoneService = locationAccessZoneService;
            _hostingEnvironment = hostingEnvironment;
            _assetTypeService = assetTypeService;
            _mineTypeService = mineTypeService;
            _acessZoneService = originService;
            _assetLocatorService = assetLocatorService;
            _storageLocationAccessTypeService = storageLocationAccessTypeService;
        }
        #region AssetType        
        public async Task<List<AssetTypeViewModel>> GetAllAssetType()
        {
            var data = await _assetTypeService.GetAll().ToListAsync();
            var vM = new List<AssetTypeViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new AssetTypeViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Description = temp.Description,
                    DefaultPath = temp.DefaultPath,
                    Revision = temp.Revision,
                    Editable = temp.Editable
                });
            }
            return vM;
        }
        public async Task<AssetTypeViewModel> GetAssetType(Guid id)
        {
            var data = await _assetTypeService.Get(id).FirstOrDefaultAsync();
            var vM = new AssetTypeViewModel()
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                DefaultPath = data.DefaultPath,
                Revision = data.Revision,
                Editable = data.Editable
            };

            return vM;
        }
        public async Task<bool> CreateAssetTypeAsync(AssetTypeViewModel viewModel)
        {
            var dataModel = new AssetType()
            {
                Name = viewModel.Name,
                DefaultPath = viewModel.DefaultPath,
                Description = viewModel.Description,
                Revision = viewModel.Revision,
                Editable = viewModel.Editable
            };

            try
            {
                var result = await _assetTypeService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditAssetTypeAsync(AssetTypeViewModel viewModel)
        {
            var dataModel = await _assetTypeService.Get(viewModel.Id).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.DefaultPath = viewModel.DefaultPath;
            dataModel.Description = viewModel.Description;
            dataModel.Revision = viewModel.Revision;
            dataModel.Editable = viewModel.Editable;
            try
            {
                var result = await _assetTypeService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteAssetTypeAsync(Guid id)
        {
            try
            {
                var dataModel = await _assetTypeService.Get(id).FirstOrDefaultAsync();

                var result = await _assetTypeService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region MineType
        public async Task<List<MineTypeViewModel>> GetAllMineType()
        {
            var data = await _mineTypeService.GetAll().ToListAsync();
            var vM = new List<MineTypeViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new MineTypeViewModel
                {
                    InternetMediaType = temp.InternetMediaType,
                    Name = temp.Name,
                    FileExtension = temp.FileExtension,
                    Reference = temp.Reference
                });
            }
            return vM;
        }
        public async Task<MineTypeViewModel> GetMineType(string name)
        {
            var data = await _mineTypeService.GetByName(name).FirstOrDefaultAsync();
            var vM = new MineTypeViewModel
                {
                    InternetMediaType = data.InternetMediaType,
                    Name = data.Name,
                    FileExtension = data.FileExtension,
                    Reference = data.Reference
                };
            
            return vM;
        }
        public async Task<bool> CreateMineTypeAsync(MineTypeViewModel viewModel)
        {
            var dataModel = new MineType()
            {
                Name = viewModel.Name,
                InternetMediaType = viewModel.InternetMediaType,
                FileExtension = viewModel.FileExtension,
                Reference = viewModel.Reference
            };

            try
            {
                var result = await _mineTypeService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditMineTypeAsync(MineTypeViewModel viewModel)
        {
            var dataModel = await _mineTypeService.GetByName(viewModel.InternetMediaType).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.FileExtension = viewModel.FileExtension;
            dataModel.Reference = viewModel.Reference;
            try
            {
                var result = await _mineTypeService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteMineTypeAsync(string name)
        {
            try
            {
                var dataModel = await _mineTypeService.GetByName(name).FirstOrDefaultAsync();

                var result = await _mineTypeService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        #endregion

        #region Storage
        public async Task<List<StorageViewModel>> GetAllStorage()
        {
            var data = await _storageService.GetAll().ToListAsync();
            var vM = new List<StorageViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new StorageViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Description = temp.Description
                });
            }
            return vM;
        }
        public async Task<StorageViewModel> GetStorage(Guid id)
        {
            var data = await _storageService.Get(id).FirstOrDefaultAsync();
            var vM = new StorageViewModel()
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description
            };
            return vM;
        }
        public async Task<bool> CreateStorageAsync(StorageViewModel viewModel)
        {
            var dataModel = new ApplicationCore.Entities.MediaAsset.Storage()
            {
                Name = viewModel.Name,
                Description = viewModel.Description
            };

            try
            {
                var result = await _storageService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditStorageAsync(StorageViewModel viewModel)
        {
            var dataModel = await _storageService.Get(viewModel.Id).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.Description = viewModel.Description;
            try
            {
                var result = await _storageService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteStorageAsync(Guid id)
        {
            try
            {
                var dataModel = await _storageService.Get(id).FirstOrDefaultAsync();

                var result = await _storageService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region StorageLocation
        public async Task<List<StorageLocationViewModel>> GetAllStorageLocation()
        {
            var data = await _storageLocationService.GetAll().ToListAsync();
            var vM = new List<StorageLocationViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new StorageLocationViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Description = temp.Description,
                    Path = temp.Path,
                    UncPath = temp.UncPath,
                    StorageType = (int)temp.StorageType,
                    StorageTypeDescription = temp.StorageTypeDescription,
                    StorageId = temp.StorageId,
                    StorageName = temp.StorageId == null ? "" : temp.Storage.Name,
                    AssetTypeId = temp.AssetTypeId,
                    AssetTypeName = temp.AssetTypeId == null ? "" : temp.AssetType.Name
                });
            }
            return vM;
        }
        public async Task<StorageLocationViewModel> GetStorageLocation(Guid id)
        {
            var data = await _storageLocationService.Get(id).FirstOrDefaultAsync();
            var vM = new StorageLocationViewModel()
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                Path = data.Path,
                UncPath = data.UncPath,
                StorageType = (int)data.StorageType,
                StorageTypeDescription = data.StorageTypeDescription,
                StorageId = data.StorageId,
                StorageName = data.StorageId == null ? "" : data.Storage.Name,
                AssetTypeId = data.AssetTypeId,
                AssetTypeName = data.AssetTypeId == null ? "" : data.AssetType.Name
            };

            return vM;
        }
        public async Task<bool> CreateStorageLocationAsync(StorageLocationViewModel viewModel)
        {
            var dataModel = new StorageLocation()
            {
                Name = viewModel.Name,
                Description = viewModel.Description,
                Path = viewModel.Path,
                UncPath = viewModel.UncPath,
                StorageId = viewModel.StorageId,
                StorageType = viewModel.StorageType,
                StorageTypeDescription = viewModel.StorageTypeDescription,
                AssetTypeId = viewModel.AssetTypeId
            };

            try
            {
                var result = await _storageLocationService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditStorageLocationAsync(StorageLocationViewModel viewModel)
        {
            var dataModel = await _storageLocationService.Get(viewModel.Id).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.Description = viewModel.Description;
            dataModel.Path = viewModel.Path;
            dataModel.UncPath = viewModel.UncPath;
            dataModel.StorageId = viewModel.StorageId;
            dataModel.StorageType = viewModel.StorageType;
            dataModel.StorageTypeDescription = viewModel.StorageTypeDescription;
            dataModel.AssetTypeId = viewModel.AssetTypeId;
            try
            {
                var result = await _storageLocationService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteStorageLocationAsync(Guid id)
        {
            try
            {
                var dataModel = await _storageLocationService.Get(id).FirstOrDefaultAsync();

                var result = await _storageLocationService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region StorageLocationAccess
        public async Task<List<StorageLocationAccessViewModel>> GetAllStorageLocationAccess()
        {
            var data = await _storageLocationAccessService.GetAll().ToListAsync();
            var vM = new List<StorageLocationAccessViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new StorageLocationAccessViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Description = temp.Description,
                    Path = temp.Path,
                    Identity = temp.Identity,
                    Port = (int)temp.Port,
                    Host = temp.Host,
                    Readable = temp.Readable,
                    Password = temp.Password,
                    Writeable = temp.Writeable,
                    StorageLocationId = temp.StorageLocationId,
                    StorageLocationName = temp.StorageLocationId == null ? "" : temp.StorageLocation.Name
                });
            }
            return vM;
        }
        public async Task<StorageLocationAccessViewModel> GetStorageLocationAccess(Guid id)
        {
            var data = await _storageLocationAccessService.Get(id).FirstOrDefaultAsync();
            var vM = new StorageLocationAccessViewModel()
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description,
                Path = data.Path,
                Identity = data.Identity,
                Port = (int)data.Port,
                Host = data.Host,
                Readable = data.Readable,
                Password = data.Password,
                Writeable = data.Writeable,
                StorageLocationId = data.StorageLocationId,
                StorageLocationName = data.StorageLocationId == null ? "" : data.StorageLocation.Name
            };

            return vM;
        }
        public async Task<bool> CreateStorageLocationAccessAsync(StorageLocationAccessViewModel viewModel)
        {
            var dataModel = new StorageLocationAccess()
            {
                Name = viewModel.Name,
                Description = viewModel.Description,
                Path = viewModel.Path,
                StorageLocationId = viewModel.StorageLocationId,
                Readable = viewModel.Readable,
                Writeable = viewModel.Writeable,
                Password = viewModel.Password,
                Host = viewModel.Host,
                Port = viewModel.Port,
                Identity = viewModel.Identity
            };

            try
            {
                var result = await _storageLocationAccessService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditStorageLocationAccessAsync(StorageLocationAccessViewModel viewModel)
        {
            var dataModel = await _storageLocationAccessService.Get(viewModel.Id).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.Description = viewModel.Description;
            dataModel.Path = viewModel.Path;
            dataModel.StorageLocationId = viewModel.StorageLocationId;
            dataModel.Readable = viewModel.Readable;
            dataModel.Writeable = viewModel.Writeable;
            dataModel.Password = viewModel.Password;
            dataModel.Host = viewModel.Host;
            dataModel.Port = viewModel.Port;
            dataModel.Identity = viewModel.Identity;
            try
            {
                var result = await _storageLocationAccessService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteStorageLocationAccessAsync(Guid id)
        {
            try
            {
                var dataModel = await _storageLocationAccessService.Get(id).FirstOrDefaultAsync();

                var result = await _storageLocationAccessService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region StorageLocationAccessZone
        public async Task<List<StorageLocationAccessZoneViewModel>> GetAllStorageLocationAccessZone()
        {
            var data = await _storageLocationAccessZoneService.GetAll().ToListAsync();
            var vM = new List<StorageLocationAccessZoneViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new StorageLocationAccessZoneViewModel
                {
                    Id = temp.Id,
                    StorageLocationAccessId = temp.StorageLocationAccessId,
                    StorageLocationAccessName = temp.StorageLocationAccessId == null ? "" : temp.StorageLocationAccess.Name,
                    AccessZoneId = temp.AccessZoneId,
                    AccessZoneName = temp.AccessZoneId == null ? "" : temp.AccessZone.Name
                });
            }
            return vM;
        }
        public async Task<StorageLocationAccessZoneViewModel> GetStorageLocationAccessZone(Guid id)
        {
            var data = await _storageLocationAccessZoneService.Get(id).FirstOrDefaultAsync();
            var vM = new StorageLocationAccessZoneViewModel()
            {
                Id = data.Id,
                StorageLocationAccessId = data.StorageLocationAccessId,
                StorageLocationAccessName = data.StorageLocationAccessId == null ? "" : data.StorageLocationAccess.Name,
                AccessZoneId = data.AccessZoneId,
                AccessZoneName = data.AccessZoneId == null ? "" : data.AccessZone.Name
            };

            return vM;
        }
        public async Task<bool> CreateStorageLocationAccessZoneAsync(StorageLocationAccessZoneViewModel viewModel)
        {
            var dataModel = new StorageLocationAccessZone()
            {
                StorageLocationAccessId = viewModel.StorageLocationAccessId,
                AccessZoneId = viewModel.AccessZoneId
            };

            try
            {
                var result = await _storageLocationAccessZoneService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditStorageLocationAccessZoneAsync(StorageLocationAccessZoneViewModel viewModel)
        {
            var dataModel = await _storageLocationAccessZoneService.Get(viewModel.Id).FirstOrDefaultAsync();

            dataModel.StorageLocationAccessId = viewModel.StorageLocationAccessId;
            dataModel.AccessZoneId = viewModel.AccessZoneId;
            try
            {
                var result = await _storageLocationAccessZoneService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteStorageLocationAccessZoneAsync(Guid id)
        {
            try
            {
                var dataModel = await _storageLocationAccessZoneService.Get(id).FirstOrDefaultAsync();

                var result = await _storageLocationAccessZoneService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region StorageLocationAccessType
        public async Task<List<StorageLocationAccessTypeViewModel>> GetAllStorageLocationAccessType()
        {
            var data = await _storageLocationAccessTypeService.GetAll().ToListAsync();
            var vM = new List<StorageLocationAccessTypeViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new StorageLocationAccessTypeViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Description = temp.Description
                });
            }
            return vM;
        }
        public async Task<StorageLocationAccessTypeViewModel> GetStorageLocationAccessType(Guid id)
        {
            var data = await _storageLocationAccessTypeService.Get(id).FirstOrDefaultAsync();
            var vM = new StorageLocationAccessTypeViewModel()
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description
            };

            return vM;
        }
        public async Task<bool> CreateStorageLocationAccessTypeAsync(StorageLocationAccessTypeViewModel viewModel)
        {
            var dataModel = new StorageLocationAccessType()
            {
                Name = viewModel.Name,
                Description = viewModel.Description
            };

            try
            {
                var result = await _storageLocationAccessTypeService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditStorageLocationAccessTypeAsync(StorageLocationAccessTypeViewModel viewModel)
        {
            var dataModel = await _storageLocationAccessTypeService.Get(viewModel.Id).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.Description = viewModel.Description;
            try
            {
                var result = await _storageLocationAccessTypeService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteStorageLocationAccessTypeAsync(Guid id)
        {
            try
            {
                var dataModel = await _storageLocationAccessTypeService.Get(id).FirstOrDefaultAsync();

                var result = await _storageLocationAccessTypeService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region AccessZone
        public async Task<List<AcessZoneViewModel>> GetAllAccessZone()
        {
            var data = await _acessZoneService.GetAll().ToListAsync();
            var vM = new List<AcessZoneViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new AcessZoneViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Description = temp.Description
                });
            }
            return vM;
        }
        public async Task<AcessZoneViewModel> GetAccessZone(Guid id)
        {
            var data = await _acessZoneService.Get(id).FirstOrDefaultAsync();
            var vM = new AcessZoneViewModel
            {
                Id = data.Id,
                Name = data.Name,
                Description = data.Description
            };
        
            return vM;
        }
        public async Task<bool> CreateAccessZoneAsync(AcessZoneViewModel viewModel)
        {
            var dataModel = new AcessZone()
            {
                Name = viewModel.Name,
                Description = viewModel.Description
            };

            try
            {
                var result = await _acessZoneService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditAccessZoneAsync(AcessZoneViewModel viewModel)
        {
            var dataModel = await _acessZoneService.Get(viewModel.Id).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.Description = viewModel.Description;
            try
            {
                var result = await _acessZoneService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteAccessZoneAsync(Guid id)
        {
            try
            {
                var dataModel = await _acessZoneService.Get(id).FirstOrDefaultAsync();

                var result = await _acessZoneService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion

        #region AssetLocator
        public async Task<List<AssetLocatorViewModel>> GetAllAssetLocator()
        {
            var data = await _assetLocatorService.GetAll().ToListAsync();
            var vM = new List<AssetLocatorViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new AssetLocatorViewModel
                {
                    Id = temp.Id,
                    ContainerMineType = temp.ContainerMineType,
                    UploadedDate = temp.UploadedDate,
                    Path = temp.Path,
                    Revision = temp.Revision,
                    AssetId = temp.AssetId,
                    AssetName = temp.AssetId == null ? "" : temp.Asset.Name,
                    StorageLocationId = temp.StorageLocationId,
                    StorageLocationName = temp.StorageLocationId == null ? "" : temp.StorageLocation.Name
                });
            }
            return vM;
        }
        public async Task<AssetLocatorViewModel> GetAssetLocator(Guid id)
        {
            var data = await _assetLocatorService.Get(id).FirstOrDefaultAsync();
            var vM = new AssetLocatorViewModel
                {
                    Id = data.Id,
                    ContainerMineType = data.ContainerMineType,
                    UploadedDate = data.UploadedDate,
                    Path = data.Path,
                    Revision = data.Revision,
                    AssetId = data.AssetId,
                    AssetName = data.AssetId == null ? "" : data.Asset.Name,
                    StorageLocationId = data.StorageLocationId,
                    StorageLocationName = data.StorageLocationId == null ? "" : data.StorageLocation.Name
                };
            
            return vM;
        }
        public async Task<bool> CreateAssetLocatorAsync(AssetLocatorViewModel viewModel)
        {
            var dataModel = new AssetLocator()
            {
                AssetId = viewModel.AssetId,
                ContainerMineType = viewModel.ContainerMineType,
                StorageLocationId = viewModel.StorageLocationId,
                UploadedDate = viewModel.UploadedDate,
                Path = viewModel.Path,
                Revision = viewModel.Revision
            };

            try
            {
                var result = await _assetLocatorService.Create(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> EditAssetLocatorAsync(AssetLocatorViewModel viewModel)
        {
            var dataModel = await _assetLocatorService.Get(viewModel.Id).FirstOrDefaultAsync();

            dataModel.AssetId = viewModel.AssetId;
            dataModel.ContainerMineType = viewModel.ContainerMineType;
            dataModel.StorageLocationId = viewModel.StorageLocationId;
            dataModel.UploadedDate = viewModel.UploadedDate;
            dataModel.Path = viewModel.Path;
            dataModel.Revision = viewModel.Revision;
            try
            {
                var result = await _assetLocatorService.Update(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> DeleteAssetLocatorAsync(Guid id)
        {
            try
            {
                var dataModel = await _assetLocatorService.Get(id).FirstOrDefaultAsync();

                var result = await _assetLocatorService.Delete(dataModel);

                if (result > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        #endregion
    }
}

