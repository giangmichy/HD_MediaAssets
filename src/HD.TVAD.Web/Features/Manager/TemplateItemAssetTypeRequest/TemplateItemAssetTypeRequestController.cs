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
	public class TemplateItemAssetTypeRequestController : Controller
	{
		private ITemplateItemService _templateItemService;
		private ITemplateItemAssetTypeRequestService _templateItemAssetTypeRequestService;
		public TemplateItemAssetTypeRequestController(
			ITemplateItemService templateItemService,
			ITemplateItemAssetTypeRequestService templateItemAssetTypeRequestService) {
			_templateItemService = templateItemService;
			_templateItemAssetTypeRequestService = templateItemAssetTypeRequestService;
		}
		[HttpGet]
		public IActionResult Index(Guid id)
		{
			var model = new TemplateItemAssetTypeRequestIndexViewModel()
			{
				TemplateItemId = id,
			};
			return View(model);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request,Guid templateItemId)
		{
			var items = await _templateItemService.Get(templateItemId).FirstOrDefaultAsync();
			var dataSourceResult = await items.TemplateItemAssetTypeRequests.ToDataSourceResultAsync(request);
			var viewModel = new List<TemplateItemAssetTypeRequestViewModel>();
			foreach (TemplateItemAssetTypeRequest item in dataSourceResult.Data)
			{
				viewModel.Add(Mapper.Map<TemplateItemAssetTypeRequestViewModel>(item));
			}
			dataSourceResult.Data = viewModel;
			return Json(dataSourceResult);
		}


		[HttpGet]
		public async Task<IActionResult> GetTemplateItemTypeAssetAsync(Guid templateItemId)
		{
			var types = await _templateItemAssetTypeRequestService
				.GetAll()
				.Where(a => a.TemplateItemId == templateItemId)
				.ToListAsync();

			var model = new List<TemplateItemAssetTypeRequestViewModel>();
			if (types.Count > 0)
			{
				foreach (var item in types)
				{
					model.Add(new TemplateItemAssetTypeRequestViewModel() {
						AssetTypeName = item.AssetType.Name,
						MinCount = item.MinCount,
						MaxCount = item.MaxCount,
						Id = item.Id,
						AssetTypeId = item.AssetTypeId,
						TemplateItemId = item.TemplateItemId
					});
				}
				return Json(model);
			}
			return Json(0);
		}
		[HttpGet]
        public IActionResult Create(Guid id)
        {
			var model = new TemplateItemAssetTypeRequestCreateViewModel()
			{
				TemplateItemId = id,
			};
            return View(model);
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(TemplateItemAssetTypeRequestCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new TemplateItemAssetTypeRequest()
				{
					TemplateItemId = viewModel.TemplateItemId,
					AssetTypeId = viewModel.AssetTypeId,
					MinCount = viewModel.MinCount,
					MaxCount = viewModel.MaxCount
				};

				try
				{
					var result = await _templateItemAssetTypeRequestService.Create(dataModel);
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
				var result = await _templateItemAssetTypeRequestService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.AssetType.Name,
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
				var resultGet = await _templateItemAssetTypeRequestService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _templateItemAssetTypeRequestService.Delete(resultGet);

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
				var result = await _templateItemAssetTypeRequestService.Get(id).FirstOrDefaultAsync();

				var model = new TemplateItemAssetTypeRequestViewModel()
				{
					Id = id,
					AssetTypeId = result.AssetTypeId,
					MinCount = result.MinCount,
					MaxCount = result.MaxCount,
					TemplateItemId = result.TemplateItemId
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TemplateItemAssetTypeRequestEditViewModel viewModel)
		{
			try
			{
				var templateItemAssetTypeRequest = await _templateItemAssetTypeRequestService.Get(viewModel.Id).FirstOrDefaultAsync();

				templateItemAssetTypeRequest.MinCount = viewModel.MinCount;
				templateItemAssetTypeRequest.MaxCount = viewModel.MaxCount;
				templateItemAssetTypeRequest.AssetTypeId = viewModel.AssetTypeId;

				var result = await _templateItemAssetTypeRequestService.Update(templateItemAssetTypeRequest);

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