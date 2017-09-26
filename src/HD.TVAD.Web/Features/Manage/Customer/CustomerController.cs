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
	public class CustomerController : Controller
	{
		private ICustomerService _customerService;
		public CustomerController(ICustomerService customerService) {
			_customerService = customerService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllCustomerAsync([DataSourceRequest]DataSourceRequest request)
		{
			var customers = _customerService.GetAll().Where(a => a.CustomerPartners != null).OrderBy(a => a.CustomerPartners.Code);

			var viewModel = new List<CustomerViewModel>();

			customers.Each(c => {
                viewModel.Add(Mapper.Map<CustomerViewModel>(c));
            });
			var dataSource = await viewModel.ToDataSourceResultAsync(request);

			foreach (CustomerViewModel customer in dataSource.Data)
			{
				if (!dataSource.Data.Cast<CustomerViewModel>().Any( a => a.Id == customer.ParentId))
				{
					customer.ParentId = null;
				}
			}
			return Json(dataSource);
		}

        [HttpGet]
        public IActionResult Create()
        {
			return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(CustomerViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new Customer()
				{
					Name = viewModel.Name,
					Address = viewModel.Address,
					TypeId = viewModel.TypeId,
					CustomerPartners = new CustomerPartner()
					{
						Code = viewModel.Code,
						ParentId = viewModel.ParentId,
					}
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
		public async Task<IActionResult> EditAsync(CustomerEditViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				try
				{
					var customer = await _customerService.Get(viewModel.Id).FirstOrDefaultAsync();
					
					customer.Address = viewModel.Address;
					customer.Name = viewModel.Name;
					customer.TypeId = viewModel.TypeId;
					customer.CustomerPartners.Code = viewModel.Code;
					customer.CustomerPartners.ParentId = viewModel.ParentId;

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
		[HttpGet]
		public async Task<IActionResult> DeleteAsync(Guid id)
		{
			try
			{
				var result = await _customerService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.Name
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
				var resultGet = await _customerService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _customerService.Delete(resultGet);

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
		public async Task<IActionResult> GetCustomerCodeAsync(Guid? parentId)
		{
			if (parentId.HasValue) // has parent
			{
				try
				{
					var parentCustomer = _customerService.Get(parentId.Value).FirstOrDefault().CustomerPartners;
					if (parentCustomer.InverseParent.Count > 0) // had children
					{
						var LastCustomers = parentCustomer.InverseParent
							.Select(a => {
								var codeElement = a.Code.Split('.');
								var stringCode = "";
								var endElement = codeElement[codeElement.Length - 1];
								var intEndElement = int.Parse(endElement);
								var nextIntEndElement = intEndElement + 1;
								for (int i = 0; i < codeElement.Length; i++)
								{
									if (i == codeElement.Length - 1)
									{
										stringCode = stringCode + '.' + nextIntEndElement.ToString();
									}
									else
									{
										if (i == 0)
										{
											stringCode = stringCode + codeElement[i];
										}
										else
										{
											stringCode = stringCode + '.' + codeElement[i];
										}
									}
								}

								return new CustomerCodeViewModel
								{
									Id = a.Id,
									StringCode = stringCode,
									Code = intEndElement
								};
							}).OrderByDescending(a => a.Code).FirstOrDefault();

						return Json(LastCustomers.StringCode);
					}
					else // no children
					{
						return Json(parentCustomer.Code + ".1"); // start by 1
					}


				}
				catch (Exception ex)
				{

					return Json(1);
				}
			}
			else // no parent
			{
				try
				{
					var rootLastCustomers = await _customerService.GetAll()
						.Where(a => a.CustomerPartners != null)
						.Where(a => !a.CustomerPartners.Code.Contains('.')).Select(a => new CustomerCodeViewModel
						{
							Id = a.Id,
							Code = int.Parse(a.CustomerPartners.Code),
							StringCode = (int.Parse(a.CustomerPartners.Code) + 1).ToString(),
						}).OrderByDescending( a => a.Code).FirstOrDefaultAsync();

					return Json(rootLastCustomers.StringCode);

				}
				catch (Exception ex)
				{

					return Json(1);
				}
				
			}
		}
	}
}