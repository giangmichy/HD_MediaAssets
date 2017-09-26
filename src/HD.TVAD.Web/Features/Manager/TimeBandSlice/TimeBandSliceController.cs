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
using AutoMapper;

namespace HD.MediaAssets.Features.Manager.TimePeriod
{
	[Area("Manager")]
	public class TimeBandSliceController : Controller
    {
		private ITimeBandSliceService _timeBandSliceService;
		private ITimeBandService _timeBandService;
		private ITimeBandSliceDurationByTypeService _timeBandSliceDurationByTypeService;

		public TimeBandSliceController(ITimeBandSliceService timeBandSliceService,
			ITimeBandService timeBandService,
			ITimeBandSliceDurationByTypeService timeBandSliceDurationByTypeService) {

			_timeBandSliceService = timeBandSliceService;
			_timeBandService = timeBandService;
			_timeBandSliceDurationByTypeService = timeBandSliceDurationByTypeService;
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
		public async Task<IActionResult> GetAllTimeBandSliceByTimeBandId(DataSourceRequest request, Guid TimeBandId)
		{

			var timeBandslices = _timeBandSliceService.GetAll().Where(t => t.TimeBandId == TimeBandId).OrderBy(s=> s.Name);
			var viewModel = new List<TimeBandSliceViewModel>();
			if (timeBandslices != null)
			{
				timeBandslices.Each(t => {
						viewModel.Add(Mapper.Map<TimeBandSliceViewModel>(t));
				});
			}


			return Json(await viewModel.ToDataSourceResultAsync(request));
		}


		[HttpGet]
		public async Task<IActionResult> Create(Guid id)
		{
			var today = DateTime.Today;
			var model = new TimeBandSliceCreateViewModel()
			{
				TimeBandId = id,
				Description = new TimeBandSliceDescriptionCreateViewModel() {
					StartDate = today,
				},
				Duration = new TimeBandSliceDurationCreateViewModel() {
					StartDate = today,
				},
			};
			return View(model);
		}
		[HttpGet]
		public async Task<IActionResult> Detail(Guid id)
		{
			var result = await _timeBandSliceService.Get(id).FirstOrDefaultAsync();
			var model = Mapper.Map<TimeBandSliceViewModel>(result);
			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> Create(TimeBandSliceCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var today = DateTime.Today;
				var timeBandSliceId = Guid.NewGuid();
				var timeBandSlice = new TimeBandSlice()
				{
					Name = viewModel.Name,
					TimeBandId = viewModel.TimeBandId
				};
				timeBandSlice.TimeBandSliceDescriptions.Add(new TimeBandSliceDescription() {
					StartDate = today,
					Description = viewModel.Description.Description,
					TimeBandSliceId = timeBandSliceId
				});
				timeBandSlice.TimeBandSliceDurations.Add(new TimeBandSliceDuration()
				{
					StartDate = today,
					Duration = viewModel.Duration.Duration,
					TimeBandSliceId = timeBandSliceId
				});
				try
				{
					var result = await _timeBandSliceService.Create(timeBandSlice);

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
		public async Task<IActionResult> Edit(Guid id)
		{

			var result = await _timeBandSliceService.Get(id).FirstOrDefaultAsync();

			var model = new TimeBandSliceEditViewModel()
			{
				Id = result.Id,
				Name = result.Name,
			};
			return View(model);
		}

		[HttpPost]
		public async Task<IActionResult> Edit(TimeBandSliceEditViewModel viewModel)
		{
			var timeBandSlice = await _timeBandSliceService.Get(viewModel.Id).FirstOrDefaultAsync();

			timeBandSlice.Name = viewModel.Name;


			if (ModelState.IsValid)
			{
				try
				{
					var result = await _timeBandSliceService.Update(timeBandSlice);

					if (result > 0)
						return Json(new JsonResponse("OK", "Edited!"));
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
		public async Task<IActionResult> Delete(Guid id)
		{
			var timebandSlice = await _timeBandSliceService.Get(id).FirstOrDefaultAsync();

			var model = new TimeBandSliceDeleteViewModel
			{
				Id = id,
				Name = timebandSlice.Name,
			};

			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> Delete(TimeBandSliceDeleteViewModel viewModel)
		{
			try
			{
				var timebandSlice = await _timeBandSliceService.Get(viewModel.Id).FirstOrDefaultAsync();

				var result = await _timeBandSliceService.Delete(timebandSlice);

				if (result > 0)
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
		public async Task<IActionResult> GetMaxDuration(Guid timeBandSliceId)
		{
			var timebandslice = await _timeBandSliceService.Get(timeBandSliceId).FirstOrDefaultAsync();

			var viewModel = new TimeBandSliceMaxDurationViewModel()
			{
				MaxDuration = timebandslice.TimeBandSliceDurations.Where(t => t.StartDate <= DateTime.Today).OrderByDescending(t => t.StartDate).FirstOrDefault().Duration,
				MaxDurationId = timebandslice.TimeBandSliceDurations.Where(t => t.StartDate <= DateTime.Today).OrderByDescending(t => t.StartDate).FirstOrDefault().Id,
				TimeBandSliceDurationByTypes = new List<TimeBandSliceDurationByTypeViewModel>(),
			};
			var timedurationbyTypes = await _timeBandSliceDurationByTypeService.GetAll().Where(t => t.TimeBandSliceDurationId == viewModel.MaxDurationId).ToListAsync();
			timedurationbyTypes.Each(t => {
				viewModel.TimeBandSliceDurationByTypes.Add(new TimeBandSliceDurationByTypeViewModel() {
					TimeBandSliceDurationId = t.TimeBandSliceDurationId,
					BookingTypeId = t.TypeId,
					BookingTypeName = t.Type.Name,
					Duration = t.Duration,
					Id = t.Id
				});
			});
			return Json(viewModel);
		}
	}
}