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
	public class RetailPriceController : Controller
	{
		private IRetailPriceService _retailPriceService;
		public RetailPriceController(IRetailPriceService retailPriceService) {
			_retailPriceService = retailPriceService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request)
		{
			var timebandPrices = _retailPriceService.GetAll();

			var viewModel = new List<RetailPriceViewModel>();

			timebandPrices.Each(c => {
                viewModel.Add(new RetailPriceViewModel() {
					Id = c.Id,
					RetailTypeId = c.RetailTypeId,
					Price =c.Price,
					RetailTypeDescription = c.RetailType.Description,
					StartDate = c.StartDate,
					TypeDetailName = c.RetailType.TypeDetail.Name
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
		public async Task<IActionResult> CreateAsync(RetailPriceCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new RetailPrice()
				{
					Price = viewModel.Price,
					StartDate = viewModel.StartDate,
					RetailTypeId = viewModel.RetailTypeId
				};

				
				try
				{
					var result = await _retailPriceService.Create(dataModel);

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
				var result = await _retailPriceService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.RetailType.TypeDetail.Name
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
				var resultGet = await _retailPriceService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _retailPriceService.Delete(resultGet);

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
				var retailPrice = await _retailPriceService.Get(id).FirstOrDefaultAsync();

				var model = new RetailPriceViewModel()
				{
					Id = retailPrice.Id,
					RetailTypeId = retailPrice.RetailTypeId,
					Price = retailPrice.Price,
					RetailTypeDescription = retailPrice.RetailType.Description,
					StartDate = retailPrice.StartDate,
					TypeDetailName = retailPrice.RetailType.TypeDetail.Name
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(RetailPriceEditViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				try
				{
					var retailPrice = await _retailPriceService.Get(viewModel.Id).FirstOrDefaultAsync();

					retailPrice.Price = viewModel.Price;
					retailPrice.RetailTypeId = viewModel.RetailTypeId;
					retailPrice.StartDate = viewModel.StartDate;

					var result = await _retailPriceService.Update(retailPrice);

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
			else
			{
				return Json(new JsonResponse("ERROR", "ModelState is not Valid!"));
			}
		}
	}
}