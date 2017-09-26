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
	public class AnnexContractController : Controller
	{
		private IAnnexContractService _annexContractService;
		public AnnexContractController(IAnnexContractService annexContractService) {
			_annexContractService = annexContractService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAnnexContractAsync([DataSourceRequest]DataSourceRequest request)
		{
			var customers = _annexContractService.GetAll().Where(a => a.AnnexContractPartners != null);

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
			var model = new AnnexContractViewModel()
			{
				ReceiveDate = DateTime.Today,
				Code = code.ToString(),
				SignDate = DateTime.Today,
			};

			return View(model);
		}
		[HttpGet]
		public IActionResult CreateContract(Guid id)
		{
			var random = new Random();
			var code = random.Next(10000, 99999);
			var model = new AnnexContractViewModel() {
				ReceiveDate = DateTime.Today,
				Code = code.ToString(),
				SignDate = DateTime.Today,
				CustomerId = id
			};
			
			return View(model);
		}

		[HttpPost]
		public async Task<IActionResult> CreateAsync(AnnexContractViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new AnnexContract()
				{
					CustomerId = viewModel.CustomerId,
					Code = viewModel.Code,
					BookingTypeId = viewModel.BookingTypeId,
					ReceiveDate = viewModel.ReceiveDate,
					AnnexContractPartners = new AnnexContractPartner()
					{
						SignDate = viewModel.SignDate,
						ScheduleCampaign = viewModel.ScheduleCampaign,
						Content = viewModel.Content,
						SponsorProgramId = viewModel.SponsorProgramId,
						SponsorTypeId = viewModel.SponsorTypeId
					}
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
		public async Task<IActionResult> CreateContractAsync(AnnexContractViewModel viewModel)
		{
			var contractId = Guid.NewGuid();
			if (ModelState.IsValid)
			{
				var dataModel = new AnnexContract()
				{
					Id = contractId,
					CustomerId = viewModel.CustomerId,
					Code = viewModel.Code,
					BookingTypeId = viewModel.BookingTypeId,
					ReceiveDate = viewModel.ReceiveDate,
					AnnexContractPartners = new AnnexContractPartner()
					{
						Id = contractId,
						SignDate = viewModel.SignDate,
						ScheduleCampaign = viewModel.ScheduleCampaign,
						Content = viewModel.Content,
						SponsorProgramId = viewModel.SponsorProgramId,
						SponsorTypeId = viewModel.SponsorTypeId
					}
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

		[HttpPost]
		public async Task<IActionResult> EditAsync(AnnexContractViewModel viewModel)
		{
			try
			{
				var annexContract = await _annexContractService.Get(viewModel.Id).FirstOrDefaultAsync();

				annexContract.Code = viewModel.Code;
				annexContract.BookingTypeId = viewModel.BookingTypeId;
				annexContract.ReceiveDate = viewModel.ReceiveDate;
				annexContract.AnnexContractPartners.SignDate = viewModel.SignDate;
				annexContract.AnnexContractPartners.ScheduleCampaign = viewModel.ScheduleCampaign;
				annexContract.AnnexContractPartners.Content = viewModel.Content;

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
		[HttpPost]
		public async Task<IActionResult> DeleteAsync(DeleteViewModel viewModel)
		{
			try
			{
				var resultGet = await _annexContractService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _annexContractService.Delete(resultGet);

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
	}
}