using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using HD.MediaAssets.Web.Services;
using HD.MediaAssets.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.MediaAssets.ApplicationCore.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace HD.MediaAssets.Web.Features.Manager
{
	[Area("Manager")]
	[Authorize]
	public class TimeBandSliceForTypeController : Controller
	{
		private ITimeBandSliceForTypeService _timeBandSliceForTypeService;
		public TimeBandSliceForTypeController(ITimeBandSliceForTypeService timeBandSliceForTypeService) {
			_timeBandSliceForTypeService = timeBandSliceForTypeService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request)
		{
			var timebandPrices = _timeBandSliceForTypeService.GetAll();

			var viewModel = new List<TimeBandSliceForTypeViewModel>();

			timebandPrices.Each(c => {
                viewModel.Add(new TimeBandSliceForTypeViewModel() {
					BookingTypeId = c.TypeId,
					BookingTypeName = c.Type.Name,
					EndDate = c.EndDate,
					Id = c.Id,
					StartDate = c.StartDate,
					TimeBandName = c.TimeBandSlice.TimeBand.TimeBandBase.Name,
					TimeBandSliceId = c.TimeBandSliceId,
					TimeBandSliceName = c.TimeBandSlice.Name
				});
            });
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(TimeBandSliceForTypeCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new TimeBandSliceForType()
				{
					EndDate = viewModel.EndDate,
					StartDate = viewModel.StartDate,
					TimeBandSliceId = viewModel.TimeBandSliceId,
					TypeId = viewModel.BookingTypeId
				};

				
				try
				{
					var result = await _timeBandSliceForTypeService.Create(dataModel);

					if (result > 0)
						return Json(new JsonResponse("OK","Created!"));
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
				var result = await _timeBandSliceForTypeService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = "",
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
				var resultGet = await _timeBandSliceForTypeService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandSliceForTypeService.Delete(resultGet);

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
				var timeBandSliceForType = await _timeBandSliceForTypeService.Get(id).FirstOrDefaultAsync();

				var model = new TimeBandSliceForTypeViewModel()
				{
					BookingTypeId = timeBandSliceForType.TypeId,
					BookingTypeName = timeBandSliceForType.Type.Name,
					EndDate = timeBandSliceForType.EndDate,
					Id = timeBandSliceForType.Id,
					StartDate = timeBandSliceForType.StartDate,
					TimeBandName = timeBandSliceForType.TimeBandSlice.TimeBand.TimeBandBase.Name,
					TimeBandSliceId = timeBandSliceForType.TimeBandSliceId,
					TimeBandSliceName = timeBandSliceForType.TimeBandSlice.Name,
					TimeBandId = timeBandSliceForType.TimeBandSlice.TimeBandId
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandSliceForTypeEditViewModel viewModel)
		{
			try
			{
				var timeBandSliceForType = await _timeBandSliceForTypeService.Get(viewModel.Id).FirstOrDefaultAsync();

				timeBandSliceForType.StartDate = viewModel.StartDate;
				timeBandSliceForType.TimeBandSliceId = viewModel.TimeBandSliceId;
				timeBandSliceForType.TypeId = viewModel.BookingTypeId;
				timeBandSliceForType.EndDate = viewModel.EndDate;

				var result = await _timeBandSliceForTypeService.Update(timeBandSliceForType);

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