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
using HD.Station.Content.Features.MAM.Shared;
using HD.Station.Content.Core.Data;

namespace HD.Station.Content.Features.MAM
{
    [Area("MAM")]
    [Authorize]
    public class ChannelLockController : MAMController
    {
        private IContentService _contentService;
        public ChannelLockController(IContentService contentService)
        {
            _contentService = contentService;
        }
        [HttpGet]
        public IActionResult Index(Guid contentId)
        {
            var model = new ChannelLockViewModel
            {
                ContentId = contentId
            };
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request, Guid contentId)
        {
            var data = await _contentService.GetAllContentChannelLocksAsync().Where(a => a.ContentId == contentId).ToListAsync();
            return Json(await data.ToDataSourceResultAsync(request));
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(ContentChannelLock viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _contentService.CreateContentChannelLockAsync(viewModel);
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
        public async Task<IActionResult> DeleteAsync(ContentChannelLock viewModel)
        {
            try
            {
                var producer = await _contentService.GetContentChannelLockAsync((Guid)viewModel.Id);
                var result = await _contentService.DeleteContentChannelLockAsync(producer);

                return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Delete);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpPost]
        public async Task<IActionResult> EditAsync(ContentChannelLock viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var producer = await _contentService.GetContentChannelLockAsync((Guid)viewModel.Id);
                    producer.ChannelId = viewModel.ChannelId;
                    producer.ContentId = viewModel.ContentId;
                    producer.StartDate = viewModel.StartDate;
                    producer.EndDate = viewModel.EndDate;

                    var lstTimebandNoLock = new List<ContentChannelLockTimeBandBaseNoLock>();
                    if (viewModel.LstTimeBandBaseNoLockId != null)
                    {
                        if (producer.LstTimeBandBaseNoLockId != null)
                        {
                            foreach (var temp in producer.LstTimeBandBaseNoLockId)
                            {
                                var data = await _contentService.GetContentChannelLockTimeBandBaseNoLockAsync(temp);
                                await _contentService.DeleteContentChannelLockTimeBandBaseNoLockAsync(data);
                            }
                        }
                        foreach (var temp in viewModel.LstTimeBandBaseNoLockId)
                        {
                            var item = new ContentChannelLockTimeBandBaseNoLock
                            {
                                LockId = producer.Id,
                                TimeBandBaseId = temp
                            };
                            await _contentService.CreateContentChannelLockTimeBandBaseNoLockAsync(item);
                        }
                    }

                    var result = await _contentService.UpdateContentChannelLockAsync(producer);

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
        public async Task<List<Channel>> GetAllChannel()
        {
            var data = await _contentService.GetAllChannelsAsync().ToListAsync();            
            return data;
        }
        [HttpGet]
        public async Task<List<TimeBand>> GetAllTimeBand()
        {
            var data = await _contentService.GetAllTimeBandsAsync().ToListAsync();            
            return data;
        }
    }
}