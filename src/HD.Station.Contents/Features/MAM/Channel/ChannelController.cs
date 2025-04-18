using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.Station.Contents.Features.MAM.Shared;
using HD.Station.Contents.Data;
using HD.Station.Security;
using HD.Station.Contents.Models;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.Features.MAM.Channels {
    [Area("MAM")]
    public class ChannelController : MAMController {
        private IChannelManager _manager;
        public ChannelController(IChannelManager manager) {

            _manager = manager;
        }
        [HttpGet]
        public IActionResult Index() {
            return View();
        }

        [HttpGet]
        [Permission(nameof(Index))]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest] DataSourceRequest request, string? filterText = null, bool includeDisabled = false)
        {
            try
            {
                var assetTypes = (await _manager.GetAllAsync())
                    .Where(a => string.IsNullOrEmpty(filterText) || a.Name.Contains(filterText) || a.Description.Contains(filterText))
                    .Where(a => includeDisabled || !a.Disabled).Select(a => new ChannelGridViewModel(a)).ToList();

                var dataSourceResult = await assetTypes.ToDataSourceResultAsync(request);

                return Json(dataSourceResult);
            }
            catch (Exception ex)
            {
                return Json(new JsonResponse("ERROR", ex.Message));
            }
        }

        [HttpGet]
        public IActionResult Create() {

            return View();
        }

        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> CreateAsync(Channel viewModel) {
            if (ModelState.IsValid) {
                var existName = (await _manager.GetAllAsync()).Any(a => a.Name.Equals(viewModel.Name));
                if (existName)
                {
                    return JsonResponse(OperationResult.Failed(new Exception("Name already exists")), ActionType.Create, viewModel.Id);
                }
                var existCode = (await _manager.GetAllAsync()).Any(a => a.Code.Equals(viewModel.Code));
                if (existCode)
                {
                    return JsonResponse(OperationResult.Failed(new Exception("Code already exists")), ActionType.Create, viewModel.Id);
                }
                try {
                    var result = await _manager.CreateAsync(viewModel);

                    return JsonResponse(result.State, ActionType.Create, viewModel.Id);
                }
                catch (Exception ex) {

                    return Json(new JsonResponse("ERROR", ex.Message));
                }
            }
            else {
                return Json(ModelState);
            }
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public async Task<IActionResult> DeleteAsync(Guid id) {
            try {
                var assetType = (await _manager.GetAsync(id)).Value;
                var viewModel = new DeleteViewModel {
                    Id = assetType.Id,
                    Name = assetType.Name,
                    Description = assetType.Description
                };

                return View(viewModel);
            }
            catch (Exception) {
                throw;
            }
        }
        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> DeleteAsync(DeleteViewModel viewModel) {
            try {
                //var assetType = await _manager.GetAsync(viewModel.Id);
                var result = await _manager.DeleteAsync(viewModel.Id);

                return JsonResponse(result, ActionType.Delete);
            }
            catch (Exception) {
                throw;
            }
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public async Task<IActionResult> EditAsync(Guid id) {
            try {
                var assetType = await _manager.GetAsync(id);

                return View(assetType.Value);
            }
            catch (Exception) {

                throw;
            }
        }
        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> EditAsync(Channel viewModel) {
            if (ModelState.IsValid) {
                var existName = (await _manager.GetAllAsync()).Any(a => !a.Id.Equals(viewModel.Id) && a.Name.Equals(viewModel.Name));
                if (existName)
                {
                    return JsonResponse(OperationResult.Failed(new Exception("Name already exists")), ActionType.Edit, viewModel.Id);
                }
                var existCode = (await _manager.GetAllAsync()).Any(a => !a.Id.Equals(viewModel.Id) && a.Code.Equals(viewModel.Code));
                if (existCode)
                {
                    return JsonResponse(OperationResult.Failed(new Exception("Code already exists")), ActionType.Edit, viewModel.Id);
                }
                try {                    
                    var result = await _manager.UpdateAsync(viewModel);
                    return JsonResponse(result, ActionType.Edit, viewModel.Id);
                }
                catch (Exception) {
                    throw;
                }
            }
            else {
                return JsonResponse(StatusType.ERROR, ModelState);
            }
        }
    }
}
