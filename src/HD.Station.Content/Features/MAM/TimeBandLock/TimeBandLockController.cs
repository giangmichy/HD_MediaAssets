using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HD.TVAD.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;

using Microsoft.EntityFrameworkCore;
using HD.Station.Content.Core.Data;
using HD.Station.Content.Features.MAM.Shared;

namespace HD.Station.Content.Features.MAM
{
    [Area("MAM")]
    [Authorize]
    public class TimeBandLockController : MAMController
    {
        private IContentService _contentService;
        public TimeBandLockController(IContentService contentTimeBandLockService)
        {

            _contentService = contentTimeBandLockService;
        }
        [HttpGet]
        public IActionResult Index(Guid contentId)
        {
            var model = new TimeBandLockViewModel
            {
                ContentId = contentId
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request, Guid contentId)
        {
            var data = await _contentService.GetAllContentTimeBandLocksAsync().Where(a => a.ContentId == contentId).ToListAsync();

            return Json(await data.ToDataSourceResultAsync(request));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(ContentTimeBandLock viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _contentService.CreateContentTimeBandLockAsync(viewModel);
                    return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Create);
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

        [HttpPost]
        public async Task<IActionResult> DeleteAsync(ContentTimeBandLock viewModel)
        {
            try
            {
                var producer = await _contentService.GetContentTimeBandLockAsync(viewModel.Id);
                var result = await _contentService.DeleteContentTimeBandLockAsync(producer);

                return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Delete);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditAsync(ContentTimeBandLock viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var producer = await _contentService.GetContentTimeBandLockAsync(viewModel.Id);
                    producer.TimeBandId = viewModel.TimeBandId;
                    producer.ContentId = viewModel.ContentId;
                    producer.StartDate = viewModel.StartDate;
                    producer.EndDate = viewModel.EndDate;

                    var result = await _contentService.UpdateContentTimeBandLockAsync(producer);

                    return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Edit);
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
        [HttpGet]
        public async Task<List<TimeBand>> GetAllTimeBand()
        {
            var data = await _contentService.GetAllTimeBandsAsync().ToListAsync();            
            return data;
        }
    }
}