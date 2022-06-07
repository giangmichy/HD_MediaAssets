using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.Station.Contents.Features.MAM.Shared;
using HD.Station.Contents.Data;
using HD.Station.Security;

namespace HD.Station.Contents.Features.MAM.TargetAudiences {
    [Area("MAM")]
    public class TargetAudienceController : MAMController {
        private ITargetAudienceManager _manager;
        public TargetAudienceController(ITargetAudienceManager manager) {

            _manager = manager;
        }
        [HttpGet]
        public IActionResult Index() {
            return View();
        }

        [HttpGet]
        [Permission(nameof(Index))]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request) {
            var assetTypes = await _manager.GetAllAsync();
            //var temp = assetTypes.ToList();
            var dataSourceResult = await assetTypes.ToDataSourceResultAsync(request);

            return Json(dataSourceResult);
        }

        [HttpGet]
        public IActionResult Create() {

            return View();
        }

        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> CreateAsync(TargetAudience viewModel) {
            if (ModelState.IsValid) {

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
        public async Task<IActionResult> EditAsync(TargetAudience viewModel) {
            if (ModelState.IsValid) {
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
