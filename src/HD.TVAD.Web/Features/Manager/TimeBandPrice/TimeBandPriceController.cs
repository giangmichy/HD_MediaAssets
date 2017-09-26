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
	public class TimeBandPriceController : Controller
	{
		private ITimeBandPriceService _timeBandPriceService;
		public TimeBandPriceController(ITimeBandPriceService timeBandPriceService) {
			_timeBandPriceService = timeBandPriceService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
		{
			var timebandPrices = _timeBandPriceService.GetAll();

			var viewModel = new List<TimeBandPriceViewModel>();

			timebandPrices.Each(c => {
                viewModel.Add(Mapper.Map<TimeBandPriceViewModel>(c));
            });
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(TimeBandPriceCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new TimeBandPrice()
				{
					Price = viewModel.Price,
					SpotBlockId = viewModel.SpotBlockId,
					StartDate = viewModel.StartDate,
					TimeBandId = viewModel.TimeBandId
				};

				
				try
				{
					var result = await _timeBandPriceService.Create(dataModel);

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
				var result = await _timeBandPriceService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.TimeBand.TimeBandBase.Name 
					+ " " + result.SpotBlock.Duration.ToString()
					+ " " + result.Price.ToString(),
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
				var resultGet = await _timeBandPriceService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandPriceService.Delete(resultGet);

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
				var result = await _timeBandPriceService.Get(id).FirstOrDefaultAsync();

				var model = Mapper.Map<TimeBandPriceViewModel>(result);
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandPriceEditViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				try
				{
					var timeBandPrice = await _timeBandPriceService.Get(viewModel.Id).FirstOrDefaultAsync();


					timeBandPrice.TimeBandId = viewModel.TimeBandId;
					timeBandPrice.SpotBlockId = viewModel.SpotBlockId;
					timeBandPrice.StartDate = viewModel.StartDate;
					timeBandPrice.Price = viewModel.Price;

					var resultUpdate = await _timeBandPriceService.Update(timeBandPrice);

					

					if (resultUpdate > 0)
						return Json(new JsonResponse("OK", "Updated!"));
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
				return Json(new JsonResponse("ERROR", "ModelState not Valid!"));
			}
		}
	}
}