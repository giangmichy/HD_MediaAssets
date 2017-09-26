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
	public class TimeBandSliceDurationByTypeController : Controller
    {
		private ITimeBandSliceDurationService _timeBandSliceDurationService;
		private ITimeBandSliceDurationByTypeService _timeBandSliceDurationByTypeService;
		public TimeBandSliceDurationByTypeController(
			ITimeBandSliceDurationService timeBandSliceDurationService,
			ITimeBandSliceDurationByTypeService timeBandSliceDurationByTypeService)
		{
			_timeBandSliceDurationService = timeBandSliceDurationService;
			_timeBandSliceDurationByTypeService = timeBandSliceDurationByTypeService;
		}
		[HttpGet]
		public async Task<IActionResult> Index(Guid id) {


			var model = new TimeBandSliceDurationByTypeIndexViewModel()
			{
				TimeBandSliceDurationId = id,
			};
			return View(model);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllTimeBandSliceDurationByTypeByTimeBandSliceDurationId(DataSourceRequest request, Guid timeBandSliceDurationId)
		{

			var timebandSlice = await _timeBandSliceDurationService.Get(timeBandSliceDurationId).FirstOrDefaultAsync();

			var model = new List<TimeBandSliceDurationByTypeViewModel>();

			foreach (var t in timebandSlice.TimeBandSliceDurationByTypes)
			{
				model.Add(new TimeBandSliceDurationByTypeViewModel()
				{
					Id = t.Id,
					Duration = t.Duration,
					BookingTypeId = t.TypeId,
					BookingTypeName = t.Type.Name
				});
			}
			return Json(model.ToDataSourceResult(request));
		}


		[HttpGet]
		public async Task<IActionResult> Create(Guid id)
		{
			var model = new TimeBandSliceDurationByTypeCreateViewModel()
			{
				TimeBandSliceDurationId = id,
			};
			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> CreateAsync(TimeBandSliceDurationByTypeCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new TimeBandSliceDurationByType()
				{
					TypeId = viewModel.BookingTypeId,
					TimeBandSliceDurationId = viewModel.TimeBandSliceDurationId,
					Duration = viewModel.Duration
				};


				try
				{
					var result = await _timeBandSliceDurationByTypeService.Create(dataModel);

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
				var result = await _timeBandSliceDurationByTypeService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.Type.Name,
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
				var resultGet = await _timeBandSliceDurationByTypeService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandSliceDurationByTypeService.Delete(resultGet);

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
				var result = await _timeBandSliceDurationByTypeService.Get(id).FirstOrDefaultAsync();

				var model = new TimeBandSliceDurationByTypeViewModel()
				{
					Id = id,
					Duration =result.Duration,
					BookingTypeId = result.TypeId,
					TimeBandSliceDurationId = result.TimeBandSliceDurationId,
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandSliceDurationByTypeEditViewModel viewModel)
		{
			try
			{
				var timeBandSliceDurationByType = await _timeBandSliceDurationByTypeService.Get(viewModel.Id).FirstOrDefaultAsync();

				timeBandSliceDurationByType.TypeId = viewModel.BookingTypeId;
				timeBandSliceDurationByType.Duration = viewModel.Duration;

				var result = await _timeBandSliceDurationByTypeService.Update(timeBandSliceDurationByType);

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