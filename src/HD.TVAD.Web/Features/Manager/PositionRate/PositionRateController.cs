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
	public class PositionRateController : Controller
	{
		private IPositionRateService _positionRateService;
		public PositionRateController(IPositionRateService positionRateService) {
			_positionRateService = positionRateService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public IActionResult IndexPositionRateTimeBand()
		{
			return View();
		}
		[HttpGet]
		public async Task<IActionResult> GetAllPositionRateAsync(DataSourceRequest request)
		{
			var positionRates = _positionRateService.GetAll();

			var viewModel = new List<PositionRateViewModel>();

			positionRates.Each(c => {
				viewModel.Add(Mapper.Map<PositionRateViewModel>(c));
				//viewModel.Add(new PositionRateViewModel() {
				//	Id = c.Id,
				//	Rate = c.Rate,
				//	EndDate = c.EndDate,
				//	StartDate = c.StartDate,
				//	TimeBandId = c.TimeBandId,
				//	TimeBandName = c.TimeBand.TimeBandBase.Name
				
				//});

			});
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}

		[HttpGet]
		public async Task<IActionResult> GetAllPositionRateTimeBandAsync(DataSourceRequest request)
		{
			var positionRates = _positionRateService.GetAllIncludeTimeBand();

			var viewModel = new List<PositionRateViewModel>();

			positionRates.Each(c => {
				viewModel.Add(Mapper.Map<PositionRateViewModel>(c));

			});
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}
		[HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(PositionRateCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new PositionRate()
				{
					StartDate = viewModel.StartDate,
					TimeBandId = viewModel.TimeBandId,
					EndDate = viewModel.EndDate,
					Rate = viewModel.Rate					
				};
				try
				{
					var result = await _positionRateService.Create(dataModel);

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
				var result = await _positionRateService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.Rate.ToString()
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
				var resultGet = await _positionRateService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _positionRateService.Delete(resultGet);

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
				var result = await _positionRateService.Get(id).FirstOrDefaultAsync();

				var model = new PositionRateViewModel()
				{
					Id = result.Id,
					Rate = result.Rate,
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
		public async Task<IActionResult> EditAsync(PositionRateEditViewModel viewModel)
		{
			//TODO: set befor model binding by attibute action
			System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.CurrentUICulture.Clone();
			customCulture.NumberFormat.NumberDecimalSeparator = ".";
			System.Globalization.CultureInfo.CurrentCulture = customCulture;
			if (ModelState.IsValid)
			{
				try
				{
					var positionRate = await _positionRateService.Get(viewModel.Id).FirstOrDefaultAsync();
					var rate = Decimal.Parse(viewModel.Rate);
					positionRate.Rate = rate;
					positionRate.StartDate = viewModel.StartDate;
					positionRate.TimeBandId = viewModel.TimeBandId;
					positionRate.EndDate = viewModel.EndDate;

					var resultUpdate = await _positionRateService.Update(positionRate);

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