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
	public class RetailContractController : Controller
	{
		private IAnnexContractService _annexContractService;
		public RetailContractController(IAnnexContractService annexContractService) {
			_annexContractService = annexContractService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
		{
			var customers = _annexContractService.GetAll().Where(a => a.AnnexContractPartners == null);

			var viewModel = new List<AnnexContractViewModel>();

			customers.Each(c => {
                viewModel.Add(Mapper.Map<AnnexContractViewModel>(c));
            });
			return Json(await viewModel.ToDataSourceResultAsync(request));
		}

        [HttpGet]
        public IActionResult Create()
		{
			var random = new Random();
			var code = random.Next(10000, 99999);

			var viewModel = new RetailContractCreateViewModel()
			{
				//CustomerId = id,
				ReceiveDate = DateTime.Today,
				Code = code.ToString(),
			};
			return View(viewModel);
		}

		[HttpGet]
		public IActionResult CreateContract(Guid id)
		{
			var random = new Random();
			var code = random.Next(10000, 99999);

			var viewModel = new RetailContractCreateViewModel() {
				CustomerId = id,
				ReceiveDate = DateTime.Today,
				Code = code.ToString(),
			};
			return View(viewModel);
		}
		[HttpPost]
		public async Task<IActionResult> CreateAsync(RetailContractCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new AnnexContract()
				{
					CustomerId = viewModel.CustomerId,
					Code = viewModel.Code,
					BookingTypeId = viewModel.BookingTypeId,
					ReceiveDate = viewModel.ReceiveDate
				};

				
				try
				{
					var result = await _annexContractService.Create(dataModel);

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
		public async Task<IActionResult> CreateContractAsync(RetailContractCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var contractId = Guid.NewGuid();
				var dataModel = new AnnexContract()
				{
					Id = contractId,
					CustomerId = viewModel.CustomerId,
					Code = viewModel.Code,
					BookingTypeId = viewModel.BookingTypeId,
					ReceiveDate = viewModel.ReceiveDate
				};


				try
				{
					var result = await _annexContractService.Create(dataModel);

					if (result > 0)
						return Redirect("/Manager/AnnexContractAsset/CreateAnnexContractAsset/" + contractId.ToString());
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
				var result = await _annexContractService.Get(id).FirstOrDefaultAsync();

				var viewModel = new DeleteViewModel()
				{
					Id = result.Id,
					Name = result.Code
				};
				return View(viewModel);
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
				var result = await _annexContractService.Get(id).FirstOrDefaultAsync();

				var model = Mapper.Map<AnnexContractViewModel>(result);
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(AnnexContractViewModel viewModel)
		{
			try
			{
				var annexContract = await _annexContractService.Get(viewModel.Id).FirstOrDefaultAsync();

				annexContract.Code = viewModel.Code;
				annexContract.BookingTypeId = viewModel.BookingTypeId;
				annexContract.ReceiveDate = viewModel.ReceiveDate;
				annexContract.CustomerId = viewModel.CustomerId;

				var resultUpdate = await _annexContractService.Update(annexContract);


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
	}
}