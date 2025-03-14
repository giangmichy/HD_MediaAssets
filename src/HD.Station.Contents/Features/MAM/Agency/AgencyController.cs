using HD.Station.Contents.Models;
using HD.Station.Security;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Mvc
{
    [Area("MAM")]
    public class AgencyController : Controller
    {
        private IAgencyManager _manager;
        private readonly IStringLocalizer _localizer;
        public AgencyController(
            IAgencyManager manager,
            IStringLocalizer<AgencyController> localizer)
        {
            _manager = manager;
            _localizer = localizer;
        }

        public async Task<IActionResult> IndexAsync()
        {
            var model = new AgencyIndexViewModel
            {

            };
            return View(model);
        }
        [Permission(nameof(IndexAsync))]
        public virtual async Task<IActionResult> ReadAsync([DataSourceRequest] DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled)
        {
            try
            {
                var start = DateTime.Now;
                var query =( await _manager.QueryAsync())
                    .Where(a => string.IsNullOrEmpty(filterText) || a.Name.Contains(filterText))
                    .Where(a => includeDisabled || !a.Disabled)
                    .AsNoTracking().AsQueryable().Select(a => new AgencyViewModel(a));
                var result = await query.ToDataSourceResultAsync(request);

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { ex.Message, ex.StackTrace });
            }
        }

        [HttpGet]
        [Permission("Edit")]
        public async Task<IActionResult> CreateAsync()
        {
            var model = new AgencyEditViewModel()
            {
               
            };
            return View(model);
        }

        [HttpPost]
        [Permission("Edit")]
        public virtual async Task<IActionResult> CreateAsync(AgencyEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                
                var agency = model.ToModel();

                var (state, viewItem) = await _manager.AddAsync(agency);
                if (state.Succeeded)
                {
                    return Json(state.ToJsonSafetyResult());
                    //return RedirectToAction("Details", new { id = viewItem.Id });
                }
                else if (state.Exception != null && state.Exception is UnauthorizedAccessException)
                {
                    return Unauthorized();
                }
                else
                {
                    var message = state.Message ?? "";
                    var exception = state.Exception;
                    while (exception != null)
                    {
                        message += exception.Message + "\n";
                        exception = exception.InnerException;
                    }
                    ViewBag.Notice = AlertModel.Error(message);
                }
            }
            return View(model);
        }
        [HttpGet("[area]/[controller]/{id:guid}")]
        [Permission(nameof(IndexAsync))]
        public virtual async Task<IActionResult> DetailsAsync(Guid id)
        {
            try
            {
                var viewItem = (await _manager.QueryAsync()).Where(a => a.Id == id).AsNoTracking().FirstOrDefault();


                if (viewItem == null)
                {
                    return NotFound();
                }
                return View(new AgencyViewModel(viewItem));
            }
            catch (Exception ex)
            {
                return NotFound();
            }

            //return View(new AdditionalAllowanceCategoryViewModel(viewItem));
        }
        [HttpGet]
        [Permission("Delete")]
        public virtual async Task<IActionResult> DeleteAsync(Guid id)
        {
            var view = new ConfirmDialogViewModel();
            var viewItem = await (await _manager.QueryAsync()).Where(a => a.Id == id).AsNoTracking().FirstOrDefaultAsync();
            if (viewItem == null)
            {
                view.Message = _localizer["This Agency was deleted or not exist"];
            }
            else
            {

                view.Id = viewItem.Id;
                view.Message = _localizer["Do you want to delete this Agency"];

            }
            return View(view);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("Delete")]
        public async Task<IActionResult> DeleteAsync(ConfirmDialogViewModel model, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var Agency = await (await _manager.QueryAsync()).Where(a => a.Id == model.Id).AsNoTracking().FirstOrDefaultAsync();
                if (Agency == null)
                {
                    model.Message = _localizer["This Agency not exist"];
                    return View(model);
                }

                var deleleResult = await _manager.DeleteByIdAsync(Agency.Id);
                if (deleleResult.Succeeded)
                {
                    var result = new JsonResult(new { Result = "OK", Message = "Delete item successful" });
                    return result;
                }
                else
                {
                    model.Message = deleleResult.Message;
                    return View(model);
                }
            }
            else
            {
                model.Message = "Model State Invalid";
                return View(model);
            }

        }

        [HttpGet]
        [Permission("Edit")]
        public virtual async Task<IActionResult> EditAsync(Guid id)
        {
            var data = await (await _manager.QueryAsync()).Where(a => a.Id == id).AsNoTracking().FirstOrDefaultAsync();

            if (data == null)
            {
                return NotFound();
            }
            var model = new AgencyEditViewModel(data)
            {
               
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("Edit")]
        public virtual async Task<IActionResult> EditAsync(AgencyEditViewModel model)
        {
            var Agency = model.ToModel();
            var state = await _manager.UpdateAsync(Agency);
            if (state.Succeeded)
            {
                ViewBag.Notice = new AlertModel()
                {
                    Contextual = "success",
                    Title = "Success",
                    Message = "Successfully edited!"
                };
                return Json(state.ToJsonSafetyResult());
                //return RedirectToAction("Details", new { id = additionalAllowanceCategory.Id });
            }
            else if (state.Exception != null && state.Exception is UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            else
            {
                var message = state.Message ?? "";
                var exception = state.Exception;
                while (exception != null)
                {
                    message += exception.Message + "\n";
                    exception = exception.InnerException;
                }
                ViewBag.Notice = AlertModel.Error(message);
            }
           
            ViewBag.Notice = state.ToAlert();
            return View(model);
        }

        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetAgencyDropdownAsync()
        {
            var agenies = await (await _manager.QueryAsync()).Where(a => !a.Disabled)
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.Name}).OrderBy(item => item.Name)
            .ToListAsync();
            return agenies;

        }
    }
}
