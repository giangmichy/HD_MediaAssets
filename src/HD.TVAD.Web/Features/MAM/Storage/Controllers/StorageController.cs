using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using HD.MediaAssets.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.MediaAssets.ApplicationCore.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using HD.MediaAssets.ApplicationCore.Entities.Storage;
using HD.MediaAssets.Web.Features.Manage.MAM.Services;
using HD.MediaAssets.Web.Storage.Models;
using HD.MediaAssets.Web.Models;

namespace HD.MediaAssets.Web.Features.Manage
{
    [Area("MAM")]
    [Authorize]
    public class StorageController : Controller
    {
        private StorageBussiness _storageBussiness;
        public StorageController(IStorageService storageService, IStorageLocationService locationService, IStorageLocationAccessService storageLocationAccessService, IStorageLocationAccessZoneService locationAccessZoneService,
            IHostingEnvironment hostingEnvironment, IAssetTypeService assetTypeService, IMineTypeService mineTypeService, IAcessZoneService originService, IAssetLocatorService assetLocatorService, IStorageLocationAccessTypeService storageLocationAccessTypeService)
        {
            _storageBussiness = new StorageBussiness(storageService, locationService, storageLocationAccessService,
                locationAccessZoneService, hostingEnvironment, assetTypeService, mineTypeService, originService, assetLocatorService, storageLocationAccessTypeService);
        }
        #region View
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult AccessZone()
        {
            return View();
        }
        [HttpGet]
        public IActionResult StorageLocationAccessType()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateStorageView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateStorageLocationView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateStorageLocationAccessView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateStorageLocationAccessZoneView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateAssetTypeView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateAssetLocatorView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateAcessZoneView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateMineTypeView()
        {
            return View();
        }

        [HttpGet]
        public ActionResult EditStorageView(Guid id)
        {
            var vM = _storageBussiness.GetStorage(id).Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult EditStorageLocationView(Guid id)
        {
            var vM = _storageBussiness.GetStorageLocation(id).Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult EditStorageLocationAccessView(Guid id)
        {
            var vM = _storageBussiness.GetStorageLocationAccess(id).Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult EditStorageLocationAccessZoneView(Guid id)
        {
            var vM = _storageBussiness.GetStorageLocationAccessZone(id).Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult EditAssetTypeView(Guid id)
        {
            var vM = _storageBussiness.GetAssetType(id).Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult EditAssetLocatorView(Guid id)
        {
            var vM = _storageBussiness.GetAssetLocator(id).Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult EditAcessZoneView(Guid id)
        {
            var vM = _storageBussiness.GetAccessZone(id).Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult EditMineTypeView(string name)
        {
            var vM = _storageBussiness.GetMineType(name).Result;
            return View(vM);
        }
        #endregion

        #region Create Action
        [HttpPost]
        public async Task<IActionResult> CreateStorage(StorageViewModel viewModel)
        {
            if (ModelState.IsValid)
            {                
                    var result = await _storageBussiness.CreateStorageAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Created!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));
                
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateStorageLocation(StorageLocationViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.CreateStorageLocationAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Created!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateStorageLocationAccess(StorageLocationAccessViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.CreateStorageLocationAccessAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Created!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateStorageLocationAccessZone(StorageLocationAccessZoneViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.CreateStorageLocationAccessZoneAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Created!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateAssetType(Storage.Models.AssetTypeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.CreateAssetTypeAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Created!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateAssetLocator(AssetLocatorViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.CreateAssetLocatorAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Created!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateAccessZone(AcessZoneViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.CreateAccessZoneAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Created!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateMineType(MineTypeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.CreateMineTypeAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Created!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        #endregion

        #region Edit Action
        [HttpPost]
        public async Task<IActionResult> EditStorage(StorageViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditStorageAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Edited!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditStorageLocation(StorageLocationViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditStorageLocationAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Edited!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditStorageLocationAccess(StorageLocationAccessViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditStorageLocationAccessAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Edited!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditStorageLocationAccessZone(StorageLocationAccessZoneViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditStorageLocationAccessZoneAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Edited!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditAssetType(Storage.Models.AssetTypeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditAssetTypeAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Edited!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditAssetLocator(AssetLocatorViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditAssetLocatorAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Edited!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditAccessZone(AcessZoneViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditAccessZoneAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Edited!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditMineType(MineTypeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditMineTypeAsync(viewModel);

                if (result)
                    return Json(new JsonResponse("OK", "Edited!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        #endregion

        #region Delete Action
        [HttpPost]
        public async Task<IActionResult> DeleteStorage(StorageViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteStorageAsync(viewModel.Id);

                if (result)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteStorageLocation(StorageLocationViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteStorageLocationAsync(viewModel.Id);

                if (result)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteStorageLocationAccess(StorageLocationAccessViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteStorageLocationAccessAsync(viewModel.Id);

                if (result)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteStorageLocationAccessZone(StorageLocationAccessZoneViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteStorageLocationAccessZoneAsync(viewModel.Id);

                if (result)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAssetType(Storage.Models.AssetTypeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteAssetTypeAsync(viewModel.Id);

                if (result)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAssetLocator(AssetLocatorViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteAssetLocatorAsync(viewModel.Id);

                if (result)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAccessZone(AcessZoneViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteAccessZoneAsync(viewModel.Id);

                if (result)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteMineType(MineTypeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteMineTypeAsync(viewModel.InternetMediaType);

                if (result)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));

            }
            else
            {
                return Json(ModelState);
            }
        }
        #endregion

        #region GetAll for View
        [HttpGet]
        public IActionResult GetAllStorage([DataSourceRequest]DataSourceRequest request)
        {
            var data = _storageBussiness.GetAllStorage().Result;            
            return Json(data.ToDataSourceResult(request));
        }
        [HttpPost]
        public List<StorageLocationViewModel> GetAllStorageLocation()
        {
            var data = _storageBussiness.GetAllStorageLocation().Result;
            return data;
        }
        [HttpPost]
        public List<StorageLocationAccessViewModel> GetAllStorageLocationAccess()
        {
            var data = _storageBussiness.GetAllStorageLocationAccess().Result;
            return data;
        }
        [HttpGet]
        public List<StorageLocationAccessZoneViewModel> GetAllStorageLocationAccessZone()
        {
            var data = _storageBussiness.GetAllStorageLocationAccessZone().Result;
            return data;
        }
        [HttpGet]
        public IActionResult GetAllStorageLocationAccessType([DataSourceRequest]DataSourceRequest request)
        {
            var data = _storageBussiness.GetAllStorageLocationAccessType().Result;
            return Json(data.ToDataSourceResult(request));
        }
        [HttpPost]
        public List<Storage.Models.AssetTypeViewModel> GetAllAssetType()
        {
            var data = _storageBussiness.GetAllAssetType().Result;
            return data;
        }
        [HttpGet]
        public IActionResult GetAllAcessZone([DataSourceRequest]DataSourceRequest request)
        {
            var data = _storageBussiness.GetAllAccessZone().Result;
            return Json(data.ToDataSourceResult(request));
        }
        [HttpPost]
        public List<AssetLocatorViewModel> GetAllAssetLocator()
        {
            var data = _storageBussiness.GetAllAssetLocator().Result;
            return data;
        }
        [HttpPost]
        public List<MineTypeViewModel> GetAllMineType()
        {
            var data = _storageBussiness.GetAllMineType().Result;
            return data;
        }
        #endregion
    }
}