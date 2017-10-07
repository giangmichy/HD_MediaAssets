using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HD.MediaAssets.Web.Services;
using HD.MediaAssets.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.MediaAssets.ApplicationCore.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;

namespace HD.MediaAssets.Web.Features.Manager
{
    [Area("Content")]
    [Authorize]
    public class AssetController : Controller
    {
        private IContentService _assetService;
        private IAssetTypeService _assetTypeService;
        private IProducerService _producerService;
        private IRegisterService _registerService;
        private IProductGroupService _productGroupService;
            
        public AssetController(IContentService assetService, IAssetTypeService assetTypeService, IProducerService producerService, IRegisterService registerService, IProductGroupService productGroupService, IFileTypeService fileTypeService, IFileExtensionService fileExtensionService,
            IStorageService storageService, ILocationService locationService, ILocationAccessZoneService locationAccessZoneService,
            IHostingEnvironment hostingEnvironment, IFileService fileService, IFileDetailService fileDetailService, IOriginService originService, ISceneService sceneService)
        {
            _assetService = assetService;
            _assetTypeService = assetTypeService;
            _producerService = producerService;
            _registerService = registerService;
            _productGroupService = productGroupService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            //var vM = GetAllAssetAsync().Result;
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> DetailAsync(Guid id)
        {
            var asset = await _assetService.Get(id).FirstOrDefaultAsync();
            var viewModel = new AssetViewModel
            {
                Id = asset.Id,
                Code = asset.Code,
                ProducerId = asset.ProducerId,
                ProducerName = asset.ProducerId == null ? "" : asset.Producer.Name,
                ProductName = asset.ProductName,
                ProductModel = asset.ProductModel,
                BlockDuration = asset.BlockDuration,
                CreateTime = asset.CreateTime,
                RegisterId = asset.RegisterId,
                RegisterName = asset.RegisterId == null ? "" : asset.Register.Name,
                ProductGroupId = asset.ProductGroupId,
                AreaId = asset.AreaId,
                ProductGroupName = asset.ProductGroupId == null ? "" : asset.ProductGroup.Name,
                Approve = asset.Approve,
                ApproveEndDate = asset.ApproveEndDate,
                LastProductModel = asset.LastProductModel,
                LastProductModelName = asset.LastProductModel == null ? "" : _assetService.Get((Guid)asset.LastProductModel).FirstOrDefaultAsync().Result.ProductName
            };

            return View(viewModel);
        }
        #region Features management
        [HttpGet]
        public ActionResult ProductGroupManagement()
        {
            var vM = GetAllProductGroupAsync().Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult RegisterManagement()
        {
            var vM = GetAllRegisterAsync().Result;
            return View(vM);
        }
        [HttpGet]
        public ActionResult ProducerManagement()
        {
            var vM = GetAllProducerAsync().Result;
            return View(vM);
        }        
        [HttpGet]
        public async Task<List<UploadViewModel>> GetAllVersion(Guid AssetId)
        {
            var assetModel = await _assetService.Get(AssetId).FirstOrDefaultAsync();
            var lstVersion = assetModel.Versions.ToList();
            var lstUploadVm = new List<UploadViewModel>();
            foreach (var temp in lstVersion)
            {
                lstUploadVm.Add(new UploadViewModel
                {
                    AssetId = AssetId,
                    Active = temp.Active,
                    AssetName = assetModel.ProductName,
                    CreateTime = temp.CreateTime,
                    SceneId = temp.SceneId,
                    Version = temp.Versions,
                    VersionId = temp.Id
                });
            }
            return lstUploadVm;
        }        
        [HttpGet]
        public ActionResult PreviewAndApprove(Guid AssetId)
        {
            try
            {
                var dataModel = GetPreviewItemByAssetId(AssetId).Result;
                return View(dataModel);
            }
            catch
            {
                return Json(new JsonResponse("Error", "File for Preview doesn't exist!"));
            }
        }
        #endregion

        #region Create
        [HttpGet]
        public ActionResult Create(Guid lastAssetId)
        {
            var assetCreateViewModel = new AssetCreateViewModel()
            {
                LastAssetId = lastAssetId,
            };
            return View(assetCreateViewModel);
        }
        [HttpGet]
        public async Task<ActionResult> EditAsync(Guid id)
        {

            var asset = await _assetService.Get(id).FirstOrDefaultAsync();

            var viewModel = new AssetViewModel
            {
                Id = asset.Id,
                Code = asset.Code,
                ProducerId = asset.ProducerId,
                ProducerName = asset.Producer == null ? "" : asset.Producer.Name,
                ProductName = asset.ProductName,
                ProductModel = asset.ProductModel,
                BlockDuration = asset.BlockDuration,
                CreateTime = asset.CreateTime,
                TypeId = asset.TypeId,
                TypeName = asset.Type == null ? "" : asset.Type.Name,
                RegisterId = asset.RegisterId,
                RegisterName = asset.Register == null ? "" : asset.Register.Name,
                ProductGroupId = asset.ProductGroupId,
                AreaId = asset.AreaId,
                ProductGroupName = asset.ProductGroup == null ? "" : asset.ProductGroup.Name,
                Approve = asset.Approve,
                ApproveEndDate = asset.ApproveEndDate,
                LastProductModel = asset.LastProductModel,
                LastProductModelName = asset.LastProductModel == null ? "" : _assetService.Get((Guid)asset.LastProductModel).FirstOrDefaultAsync().Result.ProductName
            };
            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> CreateAsync(AssetCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = new Content()
                {
                    Code = viewModel.Code,
                    ProductName = viewModel.ProductName,
                    ProductModel = viewModel.ProductModel,
                    BlockDuration = viewModel.BlockDuration,
                    TypeId = viewModel.TypeId,
                    RegisterId = viewModel.RegisterId,
                    ProducerId = viewModel.ProducerId,
                    ProductGroupId = viewModel.ProductGroupId,
                    LastProductModel = viewModel.LastProductModel,
                };

                try
                {
                    var result = await _assetService.Create(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Created!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateRegisterAsync(RegisterViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = new Register()
                {
                    Code = viewModel.Code,
                    Name = viewModel.Name,
                    Description = viewModel.Description
                };

                try
                {
                    var result = await _registerService.Create(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Created!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateProducerAsync(ProducerViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = new Producer()
                {
                    ParentId = viewModel.ParentId,
                    Name = viewModel.Name,
                    Description = viewModel.Description
                };

                try
                {
                    var result = await _producerService.Create(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Created!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateProductGroupAsync(ProductGroupViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = new ProductGroup()
                {
                    ParentId = viewModel.ParentId,
                    Name = viewModel.Name,
                    Description = viewModel.Description,
                    Code = viewModel.Code
                };

                try
                {
                    var result = await _productGroupService.Create(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Created!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        #endregion

        #region Delete
        [HttpPost]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var asset = await _assetService.Get(id).FirstOrDefaultAsync();
                if (asset.HasBooking)
                {
                    return Json(new JsonResponse("ERROR", "This asset is booked!"));
                }
                var result = await _assetService.Delete(asset);

                if (result > 0)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteProducerAsync(Guid id)
        {
            try
            {
                var dataModel = await _producerService.Get(id).FirstOrDefaultAsync();

                var result = await _producerService.Delete(dataModel);

                if (result > 0)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteProductGroupAsync(Guid id)
        {
            try
            {
                var dataModel = await _productGroupService.Get(id).FirstOrDefaultAsync();

                var result = await _productGroupService.Delete(dataModel);

                if (result > 0)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteRegisterAsync(Guid id)
        {
            try
            {
                var dataModel = await _registerService.Get(id).FirstOrDefaultAsync();

                var result = await _registerService.Delete(dataModel);

                if (result > 0)
                    return Json(new JsonResponse("OK", "Deleted!"));
                else
                    return Json(new JsonResponse("ERROR", "Fail!"));
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
        #region Edit
        [HttpPost]
        public async Task<IActionResult> EditAsync(AssetViewModel viewModel)
        {

            var asset = await _assetService.Get(viewModel.Id).FirstOrDefaultAsync();

            asset.Code = viewModel.Code;
            asset.ProductName = viewModel.ProductName;
            asset.ProductModel = viewModel.ProductModel;
            asset.BlockDuration = viewModel.BlockDuration;
            asset.CreateTime = viewModel.CreateTime;
            asset.TypeId = viewModel.TypeId;
            asset.ProductGroupId = viewModel.ProductGroupId;
            asset.Approve = viewModel.Approve;
            asset.ApproveEndDate = viewModel.ApproveEndDate;
            asset.LastProductModel = viewModel.LastProductModel;
            asset.RegisterId = viewModel.RegisterId;
            asset.ProducerId = viewModel.ProducerId;

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _assetService.Update(asset);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Updated!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditRegisterAsync(RegisterViewModel viewModel)
        {

            var model = await _registerService.Get(viewModel.Id).FirstOrDefaultAsync();

            model.Code = viewModel.Code;
            model.Name = viewModel.Name;
            model.Description = viewModel.Description;

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _registerService.Update(model);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Updated!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditProducerAsync(ProducerViewModel viewModel)
        {

            var model = await _producerService.Get(viewModel.Id).FirstOrDefaultAsync();

            model.ParentId = viewModel.ParentId;
            model.Name = viewModel.Name;
            model.Description = viewModel.Description;

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _producerService.Update(model);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Updated!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditProductGroupAsync(ProductGroupViewModel viewModel)
        {

            var model = await _productGroupService.Get(viewModel.Id).FirstOrDefaultAsync();

            model.Code = viewModel.Code;
            model.Name = viewModel.Name;
            model.Description = viewModel.Description;
            model.ParentId = viewModel.ParentId;

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _productGroupService.Update(model);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Updated!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        #endregion
        #region GetAll Asset, Area, Producer, AssetType, Register, ProductGroup, FileType
        [HttpGet]
        public async Task<List<AssetViewModel>> GetAllAssetAsync()
        {
            var assets = await _assetService.GetAll().ToListAsync();

            var viewModel = new List<AssetViewModel>();

            foreach (var asset in assets)
            {
                viewModel.Add(new AssetViewModel
                {
                    Id = asset.Id,
                    Code = asset.Code,
                    ProducerId = asset.ProducerId,
                    ProducerName = asset.Producer == null ? "" : asset.Producer.Name,
                    ProductName = asset.ProductName,
                    ProductModel = asset.ProductModel,
                    BlockDuration = asset.BlockDuration,
                    CreateTime = asset.CreateTime,
                    TypeId = asset.TypeId,
                    TypeName = asset.Type == null ? "" : asset.Type.Name,
                    RegisterId = asset.RegisterId,
                    RegisterName = asset.Register == null ? "" : asset.Register.Name,
                    ProductGroupId = asset.ProductGroupId,
                    AreaId = asset.AreaId,
                    ProductGroupName = asset.ProductGroup == null ? "" : asset.ProductGroup.Name,
                    Approve = asset.Approve,
                    ApproveEndDate = asset.ApproveEndDate,
                    LastProductModel = asset.LastProductModel,
                    LastProductModelName = asset.LastProductModel == null ? "" : _assetService.Get((Guid)asset.LastProductModel).FirstOrDefaultAsync().Result.ProductName
                });
            }
            return viewModel;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllAssetForGridAsync([DataSourceRequest]DataSourceRequest request)
        {
            var assets = await _assetService.GetAll().ToListAsync();

            var viewModel = new List<AssetViewModel>();

            foreach (var asset in assets)
            {
                viewModel.Add(new AssetViewModel
                {
                    Id = asset.Id,
                    Code = asset.Code,
                    ProducerId = asset.ProducerId,
                    ProducerName = asset.Producer == null ? "" : asset.Producer.Name,
                    ProductName = asset.ProductName,
                    ProductModel = asset.ProductModel,
                    BlockDuration = asset.BlockDuration,
                    CreateTime = asset.CreateTime,
                    TypeId = asset.TypeId,
                    TypeName = asset.Type == null ? "" : asset.Type.Name,
                    RegisterId = asset.RegisterId,
                    RegisterName = asset.Register == null ? "" : asset.Register.Name,
                    ProductGroupId = asset.ProductGroupId,
                    ProductGroupName = asset.ProductGroup == null ? "" : asset.ProductGroup.Name,
                    Approve = asset.Approve,
                    ApproveEndDate = asset.ApproveEndDate,
                    LastProductModel = asset.LastProductModel,
                    LastProductModelName = asset.LastProductModel == null ? "" : _assetService.Get((Guid)asset.LastProductModel).FirstOrDefaultAsync().Result.ProductName
                });
            }
            return Json(viewModel.ToDataSourceResult(request));
        }

        [HttpGet]
        public async Task<List<ProducerViewModel>> GetAllProducerAsync()
        {
            try
            {
                var producers = await _producerService.GetAll().ToListAsync();
                var viewModel = new List<ProducerViewModel>();
                foreach (var item in producers)
                {
                    viewModel.Add(new ProducerViewModel
                    {
                        Id = item.Id,
                        Name = item.Name,
                        ParentId = item.ParentId,
                        ParentName = item.ParentId == null ? "" : _producerService.Get((Guid)item.ParentId).FirstOrDefault().Name,
                        Description = item.Description
                    });
                }
                return viewModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<List<RegisterViewModel>> GetAllRegisterAsync()
        {
            try
            {
                var registers = await _registerService.GetAll().ToListAsync();
                var viewModel = new List<RegisterViewModel>();
                foreach (var item in registers)
                {
                    viewModel.Add(new RegisterViewModel
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Code = item.Code,
                        Description = item.Description
                    });
                }
                return viewModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<List<ProductGroupViewModel>> GetAllProductGroupAsync()
        {
            try
            {
                var pgs = await _productGroupService.GetAll().ToListAsync();
                var viewModel = new List<ProductGroupViewModel>();
                foreach (var item in pgs)
                {
                    viewModel.Add(new ProductGroupViewModel
                    {
                        Id = item.Id,
                        Name = item.Name,
                        Code = item.Code,
                        Description = item.Description,
                        ParentId = item.ParentId,
                        ParentName = item.ParentId == null ? "" : _productGroupService.Get((Guid)item.ParentId).FirstOrDefault().Name,
                    });
                }
                return viewModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Get Element by ID

        [HttpGet]
        public async Task<AssetViewModel> GetAssetAsync(Guid id)
        {
            var dataModel = await _assetService.Get(id).FirstOrDefaultAsync();
            var viewModel = new AssetViewModel
            {
                Id = dataModel.Id,
                Code = dataModel.Code,
                ProducerId = dataModel.ProducerId,
                ProducerName = dataModel.ProducerId == null ? "" : dataModel.Producer.Name,
                ProductName = dataModel.ProductName,
                ProductModel = dataModel.ProductModel,
                BlockDuration = dataModel.BlockDuration,
                CreateTime = dataModel.CreateTime,
                TypeId = dataModel.TypeId,
                TypeName = dataModel.TypeId == null ? "" : dataModel.Type.Name,
                RegisterId = dataModel.RegisterId,
                RegisterName = dataModel.RegisterId == null ? "" : dataModel.Register.Name,
                ProductGroupId = dataModel.ProductGroupId,
                AreaId = dataModel.AreaId,
                ProductGroupName = dataModel.ProductGroupId == null ? "" : dataModel.ProductGroup.Name,
                Approve = dataModel.Approve,
                ApproveEndDate = dataModel.ApproveEndDate,
                LastProductModel = dataModel.LastProductModel,
                LastProductModelName = dataModel.LastProductModel == null ? "" : _assetService.Get((Guid)dataModel.LastProductModel).FirstOrDefaultAsync().Result.ProductName
            };

            return viewModel;
        }
        [HttpGet]
        public async Task<ProducerViewModel> GetProducerAsync(Guid id)
        {
            try
            {
                var dataModel = await _producerService.Get(id).FirstOrDefaultAsync();
                var viewModel = new ProducerViewModel
                {
                    Id = dataModel.Id,
                    Name = dataModel.Name,
                    ParentId = dataModel.ParentId,
                    ParentName = dataModel.ParentId == null ? "" : _producerService.Get((Guid)dataModel.ParentId).FirstOrDefault().Name,
                    Description = dataModel.Description
                };
                return viewModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<RegisterViewModel> GetRegisterAsync(Guid id)
        {
            try
            {
                var dataModel = await _registerService.Get(id).FirstOrDefaultAsync();
                var viewModel = new RegisterViewModel
                {
                    Id = dataModel.Id,
                    Name = dataModel.Name,
                    Code = dataModel.Code,
                    Description = dataModel.Description
                };

                return viewModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpGet]
        public async Task<ProductGroupViewModel> GetProductGroupAsync(Guid id)
        {
            try
            {
                var dataModel = await _productGroupService.Get(id).FirstOrDefaultAsync();
                var viewModel = new ProductGroupViewModel
                {
                    Id = dataModel.Id,
                    Name = dataModel.Name,
                    Code = dataModel.Code,
                    Description = dataModel.Description,
                    ParentId = dataModel.ParentId,
                    ParentName = dataModel.ParentId == null ? "" : _productGroupService.Get((Guid)dataModel.ParentId).FirstOrDefault().Name,
                };
                return viewModel;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [HttpPost]
        public async Task<List<PreviewViewModel>> GetPreviewItemByAssetId(Guid AssetId)
        {
            var assetModel = await _assetService.Get(AssetId).FirstOrDefaultAsync();
            var lstVersion = assetModel.Versions.ToList();
            var lstVersionVm = new List<PreviewViewModel>();
            foreach (var version in lstVersion)
            {
                lstVersionVm.Add(new PreviewViewModel
                {
                    Id = version.Id,
                    AssetId = version.AssetId,
                    SceneId = version.SceneId,
                    Active = version.Active,
                    CreateTime = version.CreateTime,
                    Versions = version.Versions
                });
            }
            return lstVersionVm;
        }        
        #endregion
    }
}