using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using HD.MAM.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.MAM.ApplicationCore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using HD.MAM.ApplicationCore.Entities.Storage;
using HD.MAM.Web.Features.Manage.MAM.Services;
using HD.MAM.Web.Storage.Models;
using HD.MAM.Web.Models;
using HD.MAM.Web.Features.Manager;

namespace HD.MAM.Web.Features.Manage
{
    [Area("Tools")]
    [Authorize]
    public class StorageLocationAccessController : MAMController
    {
        private StorageLocationAccessBusiness _storageBussiness;
        public StorageLocationAccessController(IStorageLocationAccessService storageLocationAccessService, IHostingEnvironment hostingEnvironment)
        {
            _storageBussiness = new StorageLocationAccessBusiness(storageLocationAccessService,
                hostingEnvironment);
        }
        #region View
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }        
        
        #region Create
        
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        
        [HttpGet]
        public ActionResult Edit(Guid id)
        {
            var vM = _storageBussiness.Get(id).Result;
            return View(vM);
        }        
        
        #endregion        
        
        [HttpGet]
        public ActionResult Delete(Guid id)
        {
            var vM = _storageBussiness.Get(id).Result;
            return View(vM);
        }       
        
        #endregion

        #region Create Action
        
        [HttpPost]
        public async Task<IActionResult> Create(StorageLocationAccessViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.CreateAsync(viewModel);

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
        public async Task<IActionResult> Edit(StorageLocationAccessViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.EditAsync(viewModel);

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
        public async Task<IActionResult> Delete(StorageLocationAccessViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var result = await _storageBussiness.DeleteAsync(viewModel.Id);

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
        public IActionResult GetAll([DataSourceRequest]DataSourceRequest request)
        {
            var data = _storageBussiness.GetAll().Result;
            return Json(data.ToDataSourceResult(request));
        }        
        #endregion
    }
}