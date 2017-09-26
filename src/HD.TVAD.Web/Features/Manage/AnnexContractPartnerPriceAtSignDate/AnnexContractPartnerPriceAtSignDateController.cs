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
	public class AnnexContractPartnerPriceAtSignDateController : Controller
	{
		private IAnnexContractPartnerPriceAtSignDateService _annexContractPartnerPriceAtSignDateService;
		public AnnexContractPartnerPriceAtSignDateController(IAnnexContractPartnerPriceAtSignDateService annexContractPartnerPriceAtSignDateService) {

			_annexContractPartnerPriceAtSignDateService = annexContractPartnerPriceAtSignDateService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request)
		{
			var items = _annexContractPartnerPriceAtSignDateService.GetAll();
			var dataSourceResult = await items.ToDataSourceResultAsync(request);
			var viewModel = new List<AnnexContractPartnerPriceAtSignDateViewModel>();
			foreach (AnnexContractPartnerPriceAtSignDate item in dataSourceResult.Data)
			{
				viewModel.Add(Mapper.Map<AnnexContractPartnerPriceAtSignDateViewModel>(item));
			}
			dataSourceResult.Data = viewModel;
			return Json(dataSourceResult);
		}

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(AnnexContractPartnerPriceAtSignDateCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new AnnexContractPartnerPriceAtSignDate()
				{
					AnnexContractId = viewModel.AnnexContractId,
					StartDate = viewModel.StartDate,
					EndDate = viewModel.EndDate
				};

				try
				{
					var result = await _annexContractPartnerPriceAtSignDateService.Create(dataModel);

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
				var result = await _annexContractPartnerPriceAtSignDateService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.AnnexContract.AnnexContract.Code + " at " + result.AnnexContract.SignDate.ToString(),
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
				var resultGet = await _annexContractPartnerPriceAtSignDateService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _annexContractPartnerPriceAtSignDateService.Delete(resultGet);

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
				var result = await _annexContractPartnerPriceAtSignDateService.Get(id).FirstOrDefaultAsync();

				var model = new AnnexContractPartnerPriceAtSignDateViewModel()
				{
					Id = id,
					AnnexContractId = result.AnnexContractId,
					EndDate = result.EndDate,
					StartDate = result.StartDate
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}

		[HttpPost]
		public async Task<IActionResult> EditAsync(AnnexContractPartnerPriceAtSignDateEditViewModel viewModel)
		{
			try
			{
				var annexContractPartnerPriceAtSignDate = await _annexContractPartnerPriceAtSignDateService.Get(viewModel.Id).FirstOrDefaultAsync();

				annexContractPartnerPriceAtSignDate.EndDate = viewModel.EndDate;
				annexContractPartnerPriceAtSignDate.AnnexContractId = viewModel.AnnexContractId;

				var resultDelete = await _annexContractPartnerPriceAtSignDateService.Update(annexContractPartnerPriceAtSignDate);

				if (resultDelete > 0)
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