using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.Station.Contents.Features.MAM.Shared;
using HD.Station.Contents.Data;
using HD.Station.Security;
using System.Linq;
using Microsoft.Extensions.Localization;
using HD.Station.Contents.Models;

namespace HD.Station.Contents.Features.MAM.ProgrammeGroups
{
    [Area("MAM")]
    public class ProgrammeGroupController : MAMController
    {
        private IProgrammeGroupManager _manager;
        private readonly IStringLocalizer _localizer;
        public ProgrammeGroupController(IProgrammeGroupManager manager, IStringLocalizer<ProgrammeGroupController> localizer)
        {

            _manager = manager;
            _localizer = localizer;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Permission(nameof(Index))]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest] DataSourceRequest request, string filterText = null, bool includeDisabled = false)
        {
            var data = (await _manager.QueryAsync(filterText, includeDisabled));

            var dataSourceResult = await data.ToDataSourceResultAsync(request);

            return Json(dataSourceResult);
        }

        [HttpGet]
        [Permission(nameof(Operations.Create))]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        [Permission(nameof(Operations.Create))]
        public async Task<IActionResult> CreateAsync(ProgrammeGroup viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existItem = (await _manager.QueryAsync()).Where(m => m.Name == viewModel.Name);
                    if (existItem.Any())
                    {
                        //ModelState.AddModelError("ProgrammeGroup.Name", "ProgrammeGroup name already exists !");
                        //return Json(ModelState);
                        return Json(new JsonResponse("ERROR", "ProgrammeGroup name already exists !"));
                    }
                    var result = await _manager.AddAsync(viewModel);

                    return JsonResponse(result.State, ActionType.Create, viewModel.Id);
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
        [Permission(nameof(Operations.Read))]
        public async Task<IActionResult> DetailsAsync(Guid id, string returnUrl)
        {
            ViewBag.Id = id;
            ViewData["ReturnUrl"] = returnUrl;
            var (OResult, ViewItem) = await _manager.ReadByIdAsync(id);
            if (OResult.Succeeded)
            {
                if (ViewItem == null)
                {
                    return NotFound();
                }
                return View(new ProgrammeGroupViewModel(ViewItem));
            }
            else if (OResult.Exception != null && OResult.Exception is UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            else if (ViewItem == null)
            {
                ViewBag.Notices.Add(AlertModel.Error("Programme Group not found"));
            }
            else
            {
                ViewBag.Notice = AlertModel.Error(OResult.ToString());
                //return View();
            }
            return View(new ProgrammeGroupViewModel(default(ProgrammeGroup)));
        }
        [HttpGet]
        [Permission(nameof(Operations.Delete))]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var model = (await _manager.GetByIdAsync(id)).EditItem;
                var viewModel = new DeleteViewModel
                {
                    Id = model.Id,
                    Name = model.Name,
                    Description = model.Description
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Permission(nameof(Operations.Delete))]
        public async Task<IActionResult> DeleteAsync(DeleteViewModel viewModel)
        {
            try
            {
                //var hasChildProgramme = (await programmeManager.QueryAsync())
                //    .Where(a => a.ProgrammeGroupId.HasValue && a.ProgrammeGroupId == viewModel.Id)
                //    .ToList();
                //if (hasChildProgramme.Any())
                //{
                //    return JsonResponse(OperationResult.Failed(null, _localizer["Can not delete, this group include programmes"].Value), ActionType.Delete);
                //}
                var result = await _manager.DeleteByIdAsync(viewModel.Id);

                return JsonResponse(result, ActionType.Delete);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission(nameof(Operations.Update))]
        public async Task<IActionResult> EditAsync(Guid id)
        {
            try
            {
                var model = await _manager.GetByIdAsync(id);

                return View(model.EditItem);
            }
            catch (Exception)
            {

                throw;
            }
        }
        [HttpPost]
        [Permission(nameof(Operations.Update))]
        public async Task<IActionResult> EditAsync(ProgrammeGroup viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _manager.UpdateAsync(viewModel);
                    return JsonResponse(result, ActionType.Edit, viewModel.Id);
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
