using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Newtonsoft.Json;
using HD.MediaAssets.Web.Services;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.Web.Models;
using HD.MediaAssets.Web.Infrastructure;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace HD.MediaAssets.Features.Manager.TimePeriod
{
	[Area("Manager")]
	public class TimeBandSliceDurationController : Controller
    {
		private ITimeBandSliceDurationService _timeBandSliceDurationService;
		private ITimeBandSliceService _timeBandSliceService;
		public TimeBandSliceDurationController(
			ITimeBandSliceDurationService timeBandSliceDurationService,
			ITimeBandSliceService timeBandSliceService)
		{
			_timeBandSliceDurationService = timeBandSliceDurationService;
			_timeBandSliceService = timeBandSliceService;
		}
		[HttpGet]
		public async Task<IActionResult> Index(Guid id) {


			var model = new TimeBandSliceDurationIndexViewModel()
			{
				TimeBandSliceId = id,
			};
			return View(model);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllTimeBandSliceDurationByTimeBandSliceId(DataSourceRequest request, Guid timeBandSliceId)
		{

			var timebandSlice = await _timeBandSliceService.Get(timeBandSliceId).FirstOrDefaultAsync();

			var model = new List<TimeBandSliceDurationViewModel>();

			foreach (var t in timebandSlice.TimeBandSliceDurations)
			{
				model.Add(new TimeBandSliceDurationViewModel()
				{
					Id = t.Id,
					Duration = t.Duration,
					EndDate = t.EndDate,
					StartDate = t.StartDate,
					TimeBandSliceId = t.TimeBandSliceId
				});
			}
			return Json(model.ToDataSourceResult(request));
		}


		[HttpGet]
		public async Task<IActionResult> Create(Guid id)
		{
			var model = new TimeBandSliceDurationCreateViewModel()
			{
				TimeBandSliceId = id,
				StartDate = DateTime.Today
			};
			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> CreateAsync(TimeBandSliceDurationCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new TimeBandSliceDuration()
				{
					TimeBandSliceId = viewModel.TimeBandSliceId,
					StartDate = viewModel.StartDate,
					EndDate = viewModel.EndDate,
					Duration = viewModel.Duration
				};


				try
				{
					var result = await _timeBandSliceDurationService.Create(dataModel);

					if (result > 0)
						return Json(new JsonResponse("OK", "Created!"));
					else
						return Json(new JsonResponse("ERROR", "Fail!"));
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
		public async Task<IActionResult> DeleteAsync(Guid id)
		{
			try
			{
				var result = await _timeBandSliceDurationService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = "From " + result.StartDate.ToString("dd/MM/yyyy"),
				};
				return View(model);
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
				var resultGet = await _timeBandSliceDurationService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandSliceDurationService.Delete(resultGet);

				if (resultDelete > 0)
					return Json(new JsonResponse("OK", "Deleted!"));
				else
					return Json(new JsonResponse("ERROR", "Fail!"));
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
				var result = await _timeBandSliceDurationService.Get(id).FirstOrDefaultAsync();

				var model = new TimeBandSliceDurationViewModel()
				{
					Id = id,
					Duration = result.Duration,
					StartDate = result.StartDate,
					EndDate = result.EndDate,
					TimeBandSliceId = result.TimeBandSliceId
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandSliceDurationEditViewModel viewModel)
		{
			try
			{
				var timeBandSliceDuration = await _timeBandSliceDurationService.Get(viewModel.Id).FirstOrDefaultAsync();

				timeBandSliceDuration.Duration = viewModel.Duration;
				timeBandSliceDuration.EndDate = viewModel.EndDate;

				var result = await _timeBandSliceDurationService.Update(timeBandSliceDuration);

				if (result > 0)
					return Json(new JsonResponse("OK", "Updated!"));
				else
					return Json(new JsonResponse("ERROR", "Fail!"));
			}
			catch (Exception)
			{
				throw;
			}
		}

	}
}