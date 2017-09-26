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
using HD.MediaAssets.Web.Features.Manager.TimeBands;

namespace HD.MediaAssets.Features.Manager.TimePeriod
{
	[Area("Manager")]
	public class TimeBandDayController : Controller
	{
		public ITimeBandDayService _timeBandDayService;
		private ITimeBandService _timeBandService;

		public TimeBandDayController(ITimeBandDayService timeBandDayService
			, ITimeBandService timeBandService) {

			_timeBandDayService = timeBandDayService;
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
			var model = new TimeBandDayCreateViewModel()
			{
				StartDate = DateTime.Today,
				TimeBandId = id,
			};
			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> Create(TimeBandDayCreateViewModel formModel)
		{
			if (ModelState.IsValid)
			{

				var dayOfWeekInt = TimeBandUtil.ConvertDayOfWeekViewToSumInt(formModel.DayOfWeekView);
				var entity = new TimeBandDay()
				{
					TimeBandId = formModel.TimeBandId,
					StartDate = formModel.StartDate,
					EndDate = formModel.EndDate,
					DayOfWeeks = dayOfWeekInt
				};

				try
				{
					var result = await _timeBandDayService.Create(entity);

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
				var result = await _timeBandDayService.Get(id).FirstOrDefaultAsync();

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
				var resultGet = await _timeBandDayService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandDayService.Delete(resultGet);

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
				var result = await _timeBandDayService.Get(id).FirstOrDefaultAsync();

				var model = new TimeBandDayViewModel()
				{
					Id = id,
					DayOfWeeks = result.DayOfWeeks,
					EndDate = result.EndDate,
					StartDate = result.StartDate,
					TimeBandId = result.TimeBandId,
					DayOfWeekView = TimeBandUtil.ConvertDayOfWeekEnumToDayOfWeekViewModel((VisibleDayOfWeek)result.DayOfWeeks),
				
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandDayEditViewModel viewModel)
		{
			try
			{
				var timeBandDay = await _timeBandDayService.Get(viewModel.Id).FirstOrDefaultAsync();
				timeBandDay.EndDate = timeBandDay.EndDate;
				timeBandDay.DayOfWeeks = TimeBandUtil.ConvertDayOfWeekViewToSumInt(viewModel.DayOfWeekView);

				var result = await _timeBandDayService.Update(timeBandDay);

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
		[HttpGet]
		public async Task<IActionResult> GetAllTimeBandDayByTimeBandId(DataSourceRequest request, Guid TimeBandId)
		{

			var timeBand = await _timeBandService.Get(TimeBandId).FirstOrDefaultAsync();
			var viewModel = new List<TimeBandDayViewModel>();
			if (timeBand.TimeBandDays != null)
			{
				timeBand.TimeBandDays.Each(t => {
					viewModel.Add(new TimeBandDayViewModel()
					{
						Id = t.Id,
						StartDate = t.StartDate,
						EndDate = t.EndDate,
						TimeBandId = t.TimeBandId,
						DayOfWeeks = t.DayOfWeeks

					});
				});
			}

			return Json(viewModel.ToDataSourceResult(request));
		}
	}
}