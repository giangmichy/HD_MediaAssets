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
        private readonly IHostingEnvironment _hostingEnvironment;
        private IAssetsTypeService _assetTypeService;
        private IMineTypeService _mineTypeService;
        private IOriginService _originService;
        private ISceneService _sceneService;
        public StorageBussiness(IStorageService storageService, IStorageLocationService locationService, IStorageLocationAccessService storageLocationAccessService,IStorageLocationAccessZoneService locationAccessZoneService,
            IHostingEnvironment hostingEnvironment, IAssetsTypeService assetTypeService, IMineTypeService mineTypeService, IOriginService originService, ISceneService sceneService)
        {
            _storageService = storageService;
            _storageLocationService = locationService;
            _storageLocationAccessService = storageLocationAccessService;
            _storageLocationAccessZoneService = locationAccessZoneService;
            _hostingEnvironment = hostingEnvironment;
            _assetTypeService = assetTypeService;
            _mineTypeService = mineTypeService;
            _originService = originService;
            _sceneService = sceneService;
        }
        #region AssetType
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

        #region StorageLocationAccess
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
    }
}

