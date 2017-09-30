//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Http;
//using System.IO;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.EntityFrameworkCore;
//using HD.MediaAssets.Web.Models;
//using Microsoft.AspNetCore.Hosting;
//using HD.MediaAssets.ApplicationCore.Entities;
//using HD.MediaAssets.Web.Features.Manage.Asset.Services;
//using HD.MediaAssets.Web.Services;

//namespace HD.MediaAssets.Web.Features.Manage
//{
//    [Area("MAM")]
//    [Authorize]
//    public class UploadFilesController : Controller
//    {
//        //private Asset.Services.FileBussiness _fileService { get; set; }
//        public UploadFilesController(IStorageService storageService, ILocationService locationService, ILocationAccessZoneService locationAccessZoneService,
//            IHostingEnvironment hostingEnvironment, IFileService fileService, IFileDetailService fileDetailService, IOriginService originService, ISceneService sceneService)
//        {
//            //_fileService = new Asset.Services.FileBussiness(storageService, locationService, locationAccessZoneService, hostingEnvironment, fileService, fileDetailService, originService, sceneService);
//        }
//        public IActionResult Index()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Upload(FileUploadViewModel viewModel)
//        {
//            #region Tạo vỏ            
//            var isReadyForUpload = await _fileService.CreateFileInfo(viewModel);
//            #endregion

//            #region Upload File
//            var uploadResult = new JsonResponse("", "");
//            if (isReadyForUpload == -1)
//            {
//                uploadResult = await _fileService.Upload(viewModel);
//            }
//            else if (isReadyForUpload > 0)
//            {
//                uploadResult = new JsonResponse("OK", "Upload text content ok!");
//            }
//            else { uploadResult = new JsonResponse("ERROR", "Upload Fail!"); }
//            #endregion
//            return Json(uploadResult);
//        }
//    }
//}