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
	public class TimeBandSliceDescriptionController : Controller
    {
		private ITimeBandSliceDescriptionService _timeBandSliceDescriptionService;
		private ITimeBandSliceService _timeBandSliceService;
		public TimeBandSliceDescriptionController(
			ITimeBandSliceDescriptionService timeBandSliceDescriptionService,
			ITimeBandSliceService timeBandSliceService)
		{
			_timeBandSliceDescriptionService = timeBandSliceDescriptionService;
			_timeBandSliceService = timeBandSliceService;
		}
		[HttpGet]
		public async Task<IActionResult> Index(Guid id) {


			var model = new TimeBandSliceDescriptionIndexViewModel()
			{
				TimeBandSliceId = id,
			};
			return View(model);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllByTimeBandSliceId(DataSourceRequest request, Guid timeBandSliceId)
		{

			var timebandSlice = await _timeBandSliceService.Get(timeBandSliceId).FirstOrDefaultAsync();

			var model = new List<TimeBandSliceDescriptionViewModel>();

			foreach (var t in timebandSlice.TimeBandSliceDescriptions)
			{
				model.Add(new TimeBandSliceDescriptionViewModel()
				{
					Id = t.Id,
					Description = t.Description,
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
			var model = new TimeBandSliceDescriptionCreateViewModel()
			{
				TimeBandSliceId = id,
				StartDate = DateTime.Today
			};
			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> CreateAsync(TimeBandSliceDescriptionCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new TimeBandSliceDescription()
				{
					TimeBandSliceId = viewModel.TimeBandSliceId,
					StartDate = viewModel.StartDate,
					EndDate = viewModel.EndDate,
					Description = viewModel.Description
				};


				try
				{
					var result = await _timeBandSliceDescriptionService.Create(dataModel);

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
				var result = await _timeBandSliceDescriptionService.Get(id).FirstOrDefaultAsync();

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
				var resultGet = await _timeBandSliceDescriptionService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandSliceDescriptionService.Delete(resultGet);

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
				var result = await _timeBandSliceDescriptionService.Get(id).FirstOrDefaultAsync();

				var model = new TimeBandSliceDescriptionViewModel()
				{
					Description = result.Description,
					EndDate = result.EndDate,
					TimeBandSliceId = result.TimeBandSliceId,
					StartDate = result.StartDate,
					Id = id,
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandSliceDescriptionEditViewModel viewModel)
		{
			try
			{
				var timeBandSliceDescription = await _timeBandSliceDescriptionService.Get(viewModel.Id).FirstOrDefaultAsync();

				timeBandSliceDescription.Description = viewModel.Description;
				timeBandSliceDescription.EndDate = viewModel.EndDate;

				var result = await _timeBandSliceDescriptionService.Update(timeBandSliceDescription);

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