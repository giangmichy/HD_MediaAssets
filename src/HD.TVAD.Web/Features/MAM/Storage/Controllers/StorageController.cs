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
            IHostingEnvironment hostingEnvironment, IAssetsTypeService assetTypeService, IMineTypeService mineTypeService, IAcessZoneService originService, IAssetLocatorService assetLocatorService)
        {
            _storageBussiness = new StorageBussiness(storageService, locationService, storageLocationAccessService,
                locationAccessZoneService, hostingEnvironment, assetTypeService, mineTypeService, originService, assetLocatorService);
        }
        #region View
        [HttpGet]
        public IActionResult Index()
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

        #region GetAll for View
        [HttpPost]
        public List<StorageViewModel> GetAllStorage()
        {
            var data = _storageBussiness.GetAllStorage().Result;            
            return data;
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
        [HttpPost]
        public List<StorageLocationAccessZoneViewModel> GetAllStorageLocationAccessZone()
        {
            var data = _storageBussiness.GetAllStorageLocationAccessZone().Result;
            return data;
        }
        [HttpPost]
        public List<Storage.Models.AssetTypeViewModel> GetAllAssetType()
        {
            var data = _storageBussiness.GetAllAssetType().Result;
            return data;
        }
        [HttpPost]
        public List<AcessZoneViewModel> GetAllAcessZone()
        {
            var data = _storageBussiness.GetAllAccessZone().Result;
            return data;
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