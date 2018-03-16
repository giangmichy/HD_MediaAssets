using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HD.Station.Content.Models;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;

using Microsoft.EntityFrameworkCore;
using HD.Station.Content.Features.MAM.Shared;

namespace HD.Station.Content.Features.MAM.Registers
{
    [Area("MAM")]
    public class RegisterController : MAMController
    {
        private IContentService _registerService;
        public RegisterController(IContentService registerService)
        {

            _registerService = registerService;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
        {
            var registers = _registerService.GetAllRegistersAsync()
                .ToViewModel();
            var dataSourceResult = await registers.ToDataSourceResultAsync(request);

            return Json(dataSourceResult);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(RegisterCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = viewModel.ToDataModel();
                try
                {
                    var result = await _registerService.CreateRegisterAsync(dataModel);

                    return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Create, dataModel.Id);
                }
                catch (Exception ex)
                {

                    return Json(new JsonResponse("ERROR", ex.Message));
                }
            }
            else
                return JsonResponse(StatusType.ERROR, ModelState);
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var result = await _registerService.GetRegisterAsync(id);
                var viewModel = result.ToDeleteViewModel();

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
                var register = await _registerService.GetRegisterAsync(viewModel.Id);
                var result = await _registerService.DeleteRegisterAsync(register);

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
                var register = await _registerService.GetRegisterAsync(id);
                var viewModel = register.ToViewModel();

                return View(viewModel);
            }
            catch (Exception)
            {

                throw;
            }
        }
        [HttpPost]
        public async Task<IActionResult> EditAsync(RegisterEditViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var register = await _registerService.GetRegisterAsync(viewModel.Id);
                    register.EditDataModel(viewModel);

                    var result = await _registerService.UpdateRegisterAsync(register);

                    return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Edit, register.Id);
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
                return JsonResponse(StatusType.ERROR, ModelState);
        }
    }
}