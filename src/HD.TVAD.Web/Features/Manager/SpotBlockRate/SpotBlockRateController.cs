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
	public class SpotBlockRateController : Controller
	{
		private ISpotBlockRateService _spotBlockRateService;
		public SpotBlockRateController(ISpotBlockRateService spotBlockRateService) {
			_spotBlockRateService = spotBlockRateService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request)
		{
			var spotBlockRates = _spotBlockRateService.GetAll();

			var viewModel = new List<SpotBlockRateViewModel>();

			spotBlockRates.Each(c => {
                viewModel.Add(Mapper.Map<SpotBlockRateViewModel>(c));
            });
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}

        [HttpGet]
        public IActionResult Create()
        {
			var viewModel = new SpotBlockRateCreateViewModel()
			{
				StartDate = DateTime.Today,
			};

			return View(viewModel);
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(SpotBlockRateCreateViewModel viewModel)
		{
			System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.CurrentUICulture.Clone();
			customCulture.NumberFormat.NumberDecimalSeparator = ".";
			System.Globalization.CultureInfo.CurrentCulture = customCulture;
			if (ModelState.IsValid)
			{
				var rate = Decimal.Parse(viewModel.Rate);
				var dataModel = new SpotBlockRate()
				{
					Rate = rate,
					SpotBlockId = viewModel.SpotBlockId,
					StartDate = viewModel.StartDate,
					Description = viewModel.Description
				};
				
				try
				{
					var result = await _spotBlockRateService.Create(dataModel); //BUG: not create SpotBlockRate.Rate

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
				var result = await _spotBlockRateService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.SpotBlock.Duration.ToString() + " - " + result.Rate.ToString(),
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
				var resultGet = await _spotBlockRateService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _spotBlockRateService.Delete(resultGet);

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
				var result = await _spotBlockRateService.Get(id).FirstOrDefaultAsync();

				var model = Mapper.Map<SpotBlockRateViewModel>(result);

				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(SpotBlockRateEditViewModel viewModel)
		{
			//TODO: set befor model binding by attibute action
			System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.CurrentUICulture.Clone();
			customCulture.NumberFormat.NumberDecimalSeparator = ".";
			System.Globalization.CultureInfo.CurrentCulture = customCulture;
			if (ModelState.IsValid)
			{
				try
				{
					var spotBlockRate = await _spotBlockRateService.Get(viewModel.Id).FirstOrDefaultAsync();
					var rate = Decimal.Parse(viewModel.Rate);
					spotBlockRate.Rate = rate;
					spotBlockRate.StartDate = viewModel.StartDate;
					spotBlockRate.Description = viewModel.Description;


					var resultUpdate = await _spotBlockRateService.Update(spotBlockRate);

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