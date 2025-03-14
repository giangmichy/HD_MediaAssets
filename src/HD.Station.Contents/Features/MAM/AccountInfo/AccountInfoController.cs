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
    public class AccountInfoController : Controller
    {
        private IAccountInfoManager _manager;
        private readonly IStringLocalizer _localizer;
        private IChannelManager _channelManager;
        public AccountInfoController(
            IAccountInfoManager manager,
            IChannelManager channelManager,
            IStringLocalizer<AccountInfoController> localizer)
        {
            _manager = manager;
            _localizer = localizer;
            _channelManager = channelManager;
        }

        public async Task<IActionResult> IndexAsync(Guid? channelId)
        {
            var model = new AccountInfoIndexViewModel
            {
                ChannelId = channelId
            };
            return View(model);
        }
        [Permission(nameof(IndexAsync))]
        public virtual async Task<IActionResult> ReadAsync([DataSourceRequest] DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled, [FromForm] Guid? channelId)
        {
            try
            {
                var start = DateTime.Now;
                var query = (await _manager.QueryAsync()).Include(a => a.Channel)
                    .Where(a => string.IsNullOrEmpty(filterText) || a.UserName.Contains(filterText))
                    .Where(a => !channelId.HasValue || a.ChannelId == channelId)
                    .AsNoTracking().AsQueryable().Select(a => new AccountInfoViewModel(a));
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
        public async Task<IActionResult> CreateAsync(Guid? channelId)
        {
            var model = new AccountInfoEditViewModel()
            {
                
            };
            if (channelId.HasValue)
            {
                model.ChannelId = channelId.Value;
            }
            return View(model);
        }

        [HttpPost]
        [Permission("Edit")]
        public virtual async Task<IActionResult> CreateAsync(AccountInfoEditViewModel model)
        {
            if (ModelState.IsValid)
            {

                var platform = model.ToModel();

                var (state, viewItem) = await _manager.AddAsync(platform);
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

        [HttpGet]
        [Permission("Edit")]
        public async Task<IActionResult> ChannelAccountInfoAsync(Guid channelId)
        {
            
            var model = new AccountInfoEditViewModel()
            {
                ChannelId = channelId
            };
            var account = await (await _manager.QueryAsync()).Where(a => a.ChannelId == channelId).FirstOrDefaultAsync();
            if (account != null)
            {
                model = new AccountInfoEditViewModel(account);
            }

            return View(model);
        }

        [HttpPost]
        [Permission("Edit")]
        public virtual async Task<IActionResult> ChannelAccountInfoAsync(AccountInfoEditViewModel model)
        {
            if (ModelState.IsValid)
            {

                var accountModel = model.ToModel();
                if (accountModel.Id != Guid.Empty)
                {
                    var stateUpdate = await _manager.UpdateAsync(accountModel);
                    if (stateUpdate.Succeeded)
                    {
                        return Json(stateUpdate.ToJsonSafetyResult());
                    }
                    else
                    {
                        ViewBag.Notice = stateUpdate.ToAlert();
                    }
                }
                else
                {
                    var (state, viewItem) = await _manager.AddAsync(accountModel);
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
                return View(new AccountInfoViewModel(viewItem));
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
                view.Message = _localizer["This account was deleted or not exist"];
            }
            else
            {

                view.Id = viewItem.Id;
                view.Message = _localizer["Do you want to delete this account"];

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
                var platform = await (await _manager.QueryAsync()).Where(a => a.Id == model.Id).AsNoTracking().FirstOrDefaultAsync();
                if (platform == null)
                {
                    model.Message = _localizer["This account not exist"];
                    return View(model);
                }

                var deleleResult = await _manager.DeleteByIdAsync(platform.Id);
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
            var model = new AccountInfoEditViewModel(data)
            {

            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Permission("Edit")]
        public virtual async Task<IActionResult> EditAsync(AccountInfoEditViewModel model)
        {
            var platform = model.ToModel();
            var state = await _manager.UpdateAsync(platform);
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

        [HttpPost]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetAccountInfoDropdownListPostAsync(Guid? channelId)
        {
            var accounts = await (await _manager.QueryAsync()).Where(a => !channelId.HasValue || a.ChannelId == channelId)
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.UserName, GroupId = m.ChannelId }).OrderBy(item => item.Name)
            .ToListAsync();
            return accounts;

        }

        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<DropdownlistOption>> GetChannelDropdownAsync()
        {
            var accounts = await (await _channelManager.GetAllAsync()).Where(a => !a.Disabled)
            .Select(m => new DropdownlistOption() { Id = m.Id, Name = m.Name }).OrderBy(item => item.Name)
            .ToListAsync();
            return accounts;

        }
    }
}
