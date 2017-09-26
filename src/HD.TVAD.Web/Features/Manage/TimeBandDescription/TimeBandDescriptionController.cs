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
	public class TimeBandDescriptionController : Controller
    {
		public ITimeBandDescriptionService _timeBandDescriptionService;
		private ITimeBandService _timeBandService;

		public TimeBandDescriptionController(ITimeBandDescriptionService timeBandDescriptionService
			, ITimeBandService timeBandService)
		{

			_timeBandDescriptionService = timeBandDescriptionService;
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
			var model = new TimeBandDescriptionCreateViewModel()
			{
				StartDate = DateTime.Today,
				TimeBandId = id,
			};
			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> Create(TimeBandDescriptionCreateViewModel formModel)
		{
			if (ModelState.IsValid)
			{
				var entity = new TimeBandDescription()
				{
					TimeBandId = formModel.TimeBandId,
					StartDate = formModel.StartDate,
					EndDate = formModel.EndDate,
					Description = formModel.Description
				};

				try
				{
					var result = await _timeBandDescriptionService.Create(entity);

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
				var result = await _timeBandDescriptionService.Get(id).FirstOrDefaultAsync();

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
				var resultGet = await _timeBandDescriptionService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandDescriptionService.Delete(resultGet);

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
				var result = await _timeBandDescriptionService.Get(id).FirstOrDefaultAsync();

				var model = new TimeBandDescriptionViewModel()
				{
					Id = id,
					Description = result.Description,
					EndDate = result.EndDate,
					StartDate = result.StartDate,
					TimeBandId = result.TimeBandId
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandDescriptionEditViewModel viewModel)
		{
			try
			{
				var timebandDescription = await _timeBandDescriptionService.Get(viewModel.Id).FirstOrDefaultAsync();

				timebandDescription.Description = viewModel.Description;
				timebandDescription.EndDate = viewModel.EndDate;

				var result = await _timeBandDescriptionService.Update(timebandDescription);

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
		public async Task<IActionResult> GetAllTimeBandDescriptionByTimeBandId(DataSourceRequest request, Guid TimeBandId)
		{

			var timeBand = await _timeBandService.Get(TimeBandId).FirstOrDefaultAsync();
			var viewModel = new List<TimeBandDescriptionViewModel>();
			if (timeBand.TimeBandDescriptions != null)
			{
				timeBand.TimeBandDescriptions.Each(t => {
					viewModel.Add(new TimeBandDescriptionViewModel()
					{
						Id = t.Id,
						Description = t.Description,
						StartDate = t.StartDate,
						EndDate = t.EndDate
					});
				});
			}

			return Json(viewModel.ToDataSourceResult(request));
		}

	}
}