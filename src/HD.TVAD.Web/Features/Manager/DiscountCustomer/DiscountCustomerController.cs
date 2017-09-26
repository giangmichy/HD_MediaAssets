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
	public class DiscountCustomerController : Controller
	{
		private IDiscountCustomerService _discountCustomerService;
		public DiscountCustomerController(IDiscountCustomerService discountCustomerService) {
			_discountCustomerService = discountCustomerService;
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
		public async Task<IActionResult> GetAllDiscountCustomerAsync(DataSourceRequest request)
		{
			var positionRates = _discountCustomerService.GetAll();

			var viewModel = new List<DiscountCustomerViewModel>();

			positionRates.Each(c => {
				viewModel.Add(Mapper.Map<DiscountCustomerViewModel>(c));

			});
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}
		
		[HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(DiscountCustomerCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new DiscountCustomer()
				{
					CustomerId = viewModel.CustomerId,
					Description = viewModel.Description,
					StartDate = viewModel.StartDate,
					EndDate = viewModel.EndDate,
					Rate = viewModel.Rate					
				};

				
				try
				{
					var result = await _discountCustomerService.Create(dataModel);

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
				var result = await _discountCustomerService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.Description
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
				var resultGet = await _discountCustomerService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _discountCustomerService.Delete(resultGet);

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
				var result = await _discountCustomerService.Get(id).FirstOrDefaultAsync();

				var model = Mapper.Map<DiscountCustomerViewModel>(result);
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}

		[HttpPost]
		public async Task<IActionResult> EditAsync(DiscountCustomerEditViewModel viewModel)
		{
			//TODO: set befor model binding by attibute action
			System.Globalization.CultureInfo customCulture = (System.Globalization.CultureInfo)System.Globalization.CultureInfo.CurrentUICulture.Clone();
			customCulture.NumberFormat.NumberDecimalSeparator = ".";
			System.Globalization.CultureInfo.CurrentCulture = customCulture;
			try
			{
				var rate = Decimal.Parse(viewModel.Rate);

				var discountCustomer = await _discountCustomerService.Get(viewModel.Id).FirstOrDefaultAsync();
				discountCustomer.CustomerId = viewModel.CustomerId;
				discountCustomer.Description = viewModel.Description;
				discountCustomer.Rate = rate;
				discountCustomer.StartDate = viewModel.StartDate;
				discountCustomer.EndDate = viewModel.EndDate;

				var result = await _discountCustomerService.Update(discountCustomer);

				if (result > 0)
					return Json(new JsonResponse("OK", "Update!"));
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