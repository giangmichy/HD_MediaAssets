using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using HD.Station.MediaAssets.Services;
using HD.Station.MediaAssets.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using HD.Station.MediaAssets.Features.MAM.Shared;

namespace HD.Station.MediaAssets.Features.MAM.Producers
{
    [Area("MAM")]
    public class ProducerController : MAMController
    {
        private IMediaAssetService _mediaAssetService;
        public ProducerController(IMediaAssetService producerService)
        {

            _mediaAssetService = producerService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
        {
            var producers = _mediaAssetService.GetAllProducersAsync().ToViewModel();

            var dataSourceResult = await producers.ToDataSourceResultAsync(request);

            foreach (ProducerViewModel producer in dataSourceResult.Data)
            {
                if (!dataSourceResult.Data.Cast<ProducerViewModel>().Any(a => a.Id == producer.ParentId))
                {
                    producer.ParentId = null;
                }
            }
            return Json(dataSourceResult);
        }

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(ProducerCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = viewModel.ToDataModel();
                try
                {
                    var result = await _mediaAssetService.CreateProducerAsync(dataModel);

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
                var producer = await _mediaAssetService.GetProducerAsync(id);
                var viewModel = producer.ToDeleteViewModel();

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
                var producer = await _mediaAssetService.GetProducerAsync(viewModel.Id);
                var result = await _mediaAssetService.DeleteProducerAsync(producer);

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
                var producer = await _mediaAssetService.GetProducerAsync(id);
                var viewModel = producer.ToViewModel();

                return View(viewModel);
            }
            catch (Exception)
            {

                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditAsync(ProducerEditViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var producer = await _mediaAssetService.GetProducerAsync(viewModel.Id);
                    producer.EditDataModel(viewModel);

                    var result = await _mediaAssetService.UpdateProducerAsync(producer);

                    return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Edit, producer.Id);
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

    }
}