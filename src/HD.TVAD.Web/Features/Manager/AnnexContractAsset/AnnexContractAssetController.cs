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
	public class AnnexContractAssetController : Controller
	{
		private readonly IAnnexContractService _annexContractService;
		private readonly IAnnexContractAssetService _annexContractAssetService;
		public AnnexContractAssetController(IAnnexContractService annexContractService,
			IAnnexContractAssetService annexContractAssetService) {
			_annexContractService = annexContractService;
			_annexContractAssetService = annexContractAssetService;
		}
		[HttpGet]
		public IActionResult Index(Guid id)
		{
			var viewModel = new AnnexContractAssetIndexViewModel() {
				AnnexContractId = id,
			};
			return View(viewModel);
		}
		[HttpGet]
		public IActionResult Create(Guid id)
		{
			var viewModel = new AnnexContractAssetCreateViewModel()
			{
				AnnexContractId = id,
			//	AssetId = Guid.Parse("2B66DCDA-C7F0-4955-8585-539EC9EE5FB7"), //TODO: get from db
			};
			return View(viewModel);
		}
		[HttpGet]
		public IActionResult CreateAnnexContractAsset(Guid id)
		{
			var viewModel = new AnnexContractAssetCreateViewModel()
			{
				AnnexContractId = id,
		//		AssetId = Guid.Parse("2B66DCDA-C7F0-4955-8585-539EC9EE5FB7"), //TODO: get from db
			};
			return View(viewModel);
		}
		[HttpPost]
		public async Task<IActionResult> CreateAsync(AnnexContractAssetCreateViewModel viewModel)
		{
			var dateModel = new AnnexContractAsset()
			{
				AnnexContractId = viewModel.AnnexContractId,
				AssetId = viewModel.AssetId,
				PriceTypeDetailId = viewModel.PriceTypeDetailId,
				Price = viewModel.Price,
				Content = viewModel.Content
			};
			try
			{
				var annexContract = await _annexContractService.Get(viewModel.AnnexContractId).FirstOrDefaultAsync();

				annexContract.AnnexContractAssets.Add(dateModel);
				var result = await _annexContractService.Update(annexContract);

				if (result > 0)
				{
					return Json(viewModel);
				}
				else
				{
					return Json(result);

				}
			}
			catch (Exception)
			{

				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> CreateAnnexContractAssetAsync(AnnexContractAssetCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var annexContractAssetId = Guid.NewGuid();
				var dateModel = new AnnexContractAsset()
				{
					Id = annexContractAssetId,
					AnnexContractId = viewModel.AnnexContractId,
					AssetId = viewModel.AssetId,
					PriceTypeDetailId = viewModel.PriceTypeDetailId,
					Price = viewModel.Price,
					Content = viewModel.Content
				};
				try
				{
					var annexContract = await _annexContractService.Get(viewModel.AnnexContractId).FirstOrDefaultAsync();

					annexContract.AnnexContractAssets.Add(dateModel);
					var result = await _annexContractService.Update(annexContract);

					if (result > 0)
						return Redirect("/Manager/SpotBooking/IndexContract/" + viewModel.AnnexContractId.ToString());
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
		public async Task<IActionResult> GetAllByAnnexContractIdAsync(DataSourceRequest request ,Guid annexContractId)
		{
			var annexContract = await _annexContractService.Get(annexContractId).FirstOrDefaultAsync();
			var viewModel = new List<AnnexContractAssetViewModel>();
			if (annexContract.AnnexContractAssets != null)
			{
				var annexContractAssets = annexContract.AnnexContractAssets;
				annexContractAssets.Each(a => {
					viewModel.Add(new AnnexContractAssetViewModel() {
						Id = a.Id,
						AnnexContractId = a.AnnexContractId,
						AssetId = a.AssetId,
						PriceTypeDetailId = a.PriceTypeDetailId,
						AssetBlockDuration = a.Asset.BlockDuration,
						AssetCode = a.Asset.Code,
						AssetProductName = a.Asset.ProductName,
						Content = a.Content,
						Price = a.Price,
						PriceTypeDetailName = a.PriceTypeDetail.Name
					});
				});
			}
			else
			{
				throw new NullReferenceException();
			}

			return Json(viewModel.ToDataSourceResult(request));
		}


		[HttpGet]
		public async Task<IActionResult> DeleteAsync(Guid id)
		{
			try
			{
				var result = await _annexContractAssetService.Get(id).FirstOrDefaultAsync();

				var viewModel = new DeleteViewModel()
				{
					Id = result.Id,
					Name = result.Content
				};
				return View(viewModel);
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
				var resultGet = await _annexContractAssetService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _annexContractAssetService.Delete(resultGet);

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
				var result = await _annexContractAssetService.Get(id).FirstOrDefaultAsync();

				var viewModel = new AnnexContractAssetViewModel()
				{
					Id = result.Id,
					AssetCode = result.Asset.Code,
					AssetId = result.AssetId,
					AnnexContractId = result.AnnexContractId,
					PriceTypeDetailId = result.PriceTypeDetailId,
					Content = result.Content,
					Price = result.Price,
				};
				return View(viewModel);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(AnnexContractAssetEditViewModel viewModel)
		{
			try
			{
				var annexContractAsset= await _annexContractAssetService.Get(viewModel.Id).FirstOrDefaultAsync();

				annexContractAsset.Price = viewModel.Price;
				annexContractAsset.PriceTypeDetailId = viewModel.PriceTypeDetailId;
				annexContractAsset.AssetId = viewModel.AssetId;
				annexContractAsset.Content = viewModel.Content;


				var result = await _annexContractAssetService.Update(annexContractAsset);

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
	}
}