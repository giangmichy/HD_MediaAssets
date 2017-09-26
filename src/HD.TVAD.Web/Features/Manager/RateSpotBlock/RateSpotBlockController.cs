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
	//
	public class RateSpotBlockController : Controller
	{
		private IRateSpotBlockService _rateSpotBlockService;
		public RateSpotBlockController(IRateSpotBlockService rateSpotBlockService) {
			_rateSpotBlockService = rateSpotBlockService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request)
		{
			var spotBlockRates = _rateSpotBlockService.GetAll();

			var viewModel = new List<RateSpotBlockViewModel>();

			spotBlockRates.Each(c => {
                viewModel.Add(Mapper.Map<RateSpotBlockViewModel>(c));
            });
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(RateSpotBlockCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new RateSpotBlock()
				{
					Rate = viewModel.Rate,
					SpotBlockId = viewModel.SpotBlockId,
					TypeDetail = new TypeDetail() {
						Name = viewModel.Name,
						TypeId = viewModel.TypeId
					}
				};

				
				try
				{
					var result = await _rateSpotBlockService.Create(dataModel);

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
				var result = await _rateSpotBlockService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.TypeDetail.Name + " " + result.Rate.ToString(),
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
				var resultGet = await _rateSpotBlockService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _rateSpotBlockService.Delete(resultGet);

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
				var result = await _rateSpotBlockService.Get(id).FirstOrDefaultAsync();

				var model = Mapper.Map<RateSpotBlockViewModel>(result);

				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(RateSpotBlockEditViewModel viewModel)
		{
			//TODO: set befor model binding by attibute action
			System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.CurrentUICulture.Clone();
			customCulture.NumberFormat.NumberDecimalSeparator = ".";
			System.Globalization.CultureInfo.CurrentCulture = customCulture;
			if (ModelState.IsValid)
			{
				try
				{
					var rateSpotBlock = await _rateSpotBlockService.Get(viewModel.Id).FirstOrDefaultAsync();
					var rate = Decimal.Parse(viewModel.Rate);
					rateSpotBlock.Rate = rate;
					rateSpotBlock.SpotBlockId = viewModel.SpotBlockId;
					rateSpotBlock.TypeDetail.TypeId = viewModel.TypeId;
					rateSpotBlock.TypeDetail.Name = viewModel.Name;


					var resultUpdate = await _rateSpotBlockService.Update(rateSpotBlock);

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