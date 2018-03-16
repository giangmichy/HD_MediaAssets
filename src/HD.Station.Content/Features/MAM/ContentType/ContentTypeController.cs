using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HD.Station.Content.Models;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.Station.Content.Features.MAM.Shared;

namespace HD.Station.Content.Features.MAM.ContentTypes
{
    [Area("MAM")]
    public class ContentTypeController : MAMController
    {
        private IContentService _mediaAssetService;
        public ContentTypeController(IContentService assetTypeService)
        {

            _mediaAssetService = assetTypeService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
        {
            var assetTypes = _mediaAssetService.GetAllContentTypesAsync()
                .ToViewModel();
            var dataSourceResult = await assetTypes.ToDataSourceResultAsync(request);

            return Json(dataSourceResult);
        }

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(AssetTypeCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = viewModel.ToDataModel();
                try
                {
                    var result = await _mediaAssetService.CreateContentTypeAsync(dataModel);

                    return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Create, dataModel.Id);
                }
                catch (Exception ex)
                {

                    return Json(new JsonResponse("ERROR", ex.Message));
                }
            }
            else
            {
                return Json(ModelState);
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var assetType = await _mediaAssetService.GetContentTypeAsync(id);
                var viewModel = assetType.ToDeleteViewModel();

                return View(viewModel);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> DeleteAsync(DeleteViewModel viewModel)
        {
            try
            {
                var assetType = await _mediaAssetService.GetContentTypeAsync(viewModel.Id);
                var result = await _mediaAssetService.DeleteContentTypeAsync(assetType);

                return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Delete);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditAsync(Guid id)
        {
            try
            {
                var assetType = await _mediaAssetService.GetContentTypeAsync(id);
                var viewModel = assetType.ToViewModel();

                return View(viewModel);
            }
            catch (Exception)
            {

                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditAsync(AssetTypeEditViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var assetType = await _mediaAssetService.GetContentTypeAsync(viewModel.Id);
                    assetType.EditDataModel(viewModel);

                    var result = await _mediaAssetService.UpdateContentTypeAsync(assetType);
                    return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Edit, assetType.Id);
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return JsonResponse(StatusType.ERROR, ModelState);
            }
        }
    }
}