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
	public class RetailCustomerController : Controller
	{
		private ICustomerService _customerService;
		public RetailCustomerController(ICustomerService customerService) {
			_customerService = customerService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
		{
			var customers = _customerService.GetAll().Where(c => c.CustomerPartners == null);

			var viewModel = new List<CustomerViewModel>();

			customers.Each(spot => {
                viewModel.Add(Mapper.Map<CustomerViewModel>(spot));
            });
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

		[HttpGet]
		public IActionResult CreateCustomer()
		{

			return View();
		}

		[HttpPost]
		public async Task<IActionResult> CreateAsync(RetailCustomerViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new Customer()
				{
					Name = viewModel.Name,
					Address = viewModel.Address,
					TypeId = viewModel.TypeId
				};

				try
				{
					var result = await _customerService.Create(dataModel);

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
		[HttpPost]
		public async Task<IActionResult> CreateCustomerAsync(RetailCustomerViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var customerId = Guid.NewGuid();
				var dataModel = new Customer()
				{
					Id = customerId,
					Name = viewModel.Name,
					Address = viewModel.Address,
					TypeId = viewModel.TypeId
				};

				try
				{
					var result = await _customerService.Create(dataModel);

					if (result > 0)
						return Redirect("/Manager/RetailContract/CreateContract/" + customerId.ToString());
					else
						return View(viewModel);
				}
				catch (Exception)
				{
					throw;
				}
			}
			else
			{
				return View(viewModel);
			}
		}

		[HttpGet]
		public async Task<IActionResult> DeleteAsync(Guid id)
		{
			try
			{
				var result = await _customerService.Get(id).FirstOrDefaultAsync();

				var viewModel = new DeleteViewModel()
				{
					Id = result.Id,
					Name = result.Name
				};
				return View(viewModel);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> DeleteAsync(SpotBlockDeleteViewModel viewModel)
		{
			try
			{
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
				var result = await _customerService.Get(id).FirstOrDefaultAsync();

				var model = Mapper.Map<CustomerViewModel>(result);
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(RetailCustomerEditViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				try
				{
					var customer = await _customerService.Get(viewModel.Id).FirstOrDefaultAsync();

					customer.Address = viewModel.Address;
					customer.Name = viewModel.Name;
					customer.TypeId = viewModel.TypeId;

					var result = await _customerService.Update(customer);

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
			else
			{
				return Json(ModelState);
			}
		}
	}
}