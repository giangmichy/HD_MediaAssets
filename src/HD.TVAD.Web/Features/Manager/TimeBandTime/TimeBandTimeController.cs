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
using HD.MediaAssets.Web;

namespace HD.MediaAssets.Features.Manager.TimePeriod
{
	[Area("Manager")]
	public class TimeBandTimeController : Controller
    {
		public ITimeBandTimeService _timeBandTimeService;
		private ITimeBandService _timeBandService;

		public TimeBandTimeController(ITimeBandTimeService timeBandTimeService
			, ITimeBandService timeBandService) {

			_timeBandTimeService = timeBandTimeService;
			_timeBandService = timeBandService;
		}
		[HttpGet]
		public async Task<IActionResult> Index(Guid id) {


			var model = new TimeBandSliceIndexViewModel()
			{
				TimeBandId = id,
			};
			return View(model);
		}
		

		[HttpGet]
		public async Task<IActionResult> Create(Guid id)
		{
			var model = new TimeBandTimeCreateViewModel()
			{
				StartDate = DateTime.Today,
				TimeBandId = id,
				EndTime = DateTime.Today.TimeOfDay,
				StartTimeOfDay = DateTime.Today.TimeOfDay,
			};
			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> Create(TimeBandTimeCreateViewModel formModel)
		{
			if (ModelState.IsValid)
			{
				var entity = new TimeBandTime()
				{
					TimeBandId = formModel.TimeBandId,
					StartDate = formModel.StartDate,
					EndDate = formModel.EndDate,
					StartTimeOfDay = formModel.StartTimeOfDay,
					Duration = TimeBandUtil.ConvertDurationTimeToInt(formModel.StartTimeOfDay, formModel.EndTime, formModel.NextDay)
				};

				try
				{
					var result = await _timeBandTimeService.Create(entity);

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
		public async Task<IActionResult> GetAllTimeBandTimeByTimeBandId(DataSourceRequest request, Guid TimeBandId)
		{

			var timeBand = await _timeBandService.Get(TimeBandId).FirstOrDefaultAsync();
			var viewModel = new List<TimeBandTimeViewModel>();
			if (timeBand.TimeBandTimes != null)
			{
				timeBand.TimeBandTimes.Each(t => {
					viewModel.Add(new TimeBandTimeViewModel()
					{
						Id = t.Id,
						StartDate = t.StartDate,
						EndDate = t.EndDate,
						Duration = t.Duration,
						StartTimeOfDay = t.StartTimeOfDay,
						TimeBandId = t.TimeBandId
						
					});
				});
			}

			return Json(viewModel.ToDataSourceResult(request));
		}

		[HttpGet]
		public async Task<IActionResult> DeleteAsync(Guid id)
		{
			try
			{
				var result = await _timeBandTimeService.Get(id).FirstOrDefaultAsync();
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
				var resultGet = await _timeBandTimeService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandTimeService.Delete(resultGet);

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
				var result = await _timeBandTimeService.Get(id).FirstOrDefaultAsync();
				var endTime = new TimeSpan();
				var nextDay = false;
				var duration = result.Duration;
				var durationLeftTo24h = new TimeSpan(24, 0, 0) - result.StartTimeOfDay;
				var durationTimeSpan = new TimeSpan(0, 0, duration);
				if (durationTimeSpan < durationLeftTo24h) // in day
				{
					endTime = result.StartTimeOfDay + durationTimeSpan;
				}
				else
				{
					nextDay = true;
					endTime = durationTimeSpan - durationLeftTo24h;
				}
				var model = new TimeBandTimeViewModel()
				{
					Id = id,
					Duration = result.Duration,
					TimeBandId = result.TimeBandId,
					StartDate = result.StartDate,
					EndDate = result.EndDate,
					StartTimeOfDay = result.StartTimeOfDay,
					EndTime = endTime,
					NextDay = nextDay,
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandTimeEditViewModel viewModel)
		{
			try
			{
				var timeBandTime = await _timeBandTimeService.Get(viewModel.Id).FirstOrDefaultAsync();

				timeBandTime.Duration = TimeBandUtil.ConvertDurationTimeToInt(viewModel.StartTimeOfDay, viewModel.EndTime, viewModel.NextDay);
				timeBandTime.StartTimeOfDay = viewModel.StartTimeOfDay;
				timeBandTime.EndDate = viewModel.EndDate;

				var result = await _timeBandTimeService.Update(timeBandTime);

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