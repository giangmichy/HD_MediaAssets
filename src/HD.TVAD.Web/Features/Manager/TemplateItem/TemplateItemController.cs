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
	public class TemplateItemController : Controller
	{
		private ITemplateItemService _templateItemService;
		private ITemplateService _templateService;
		public TemplateItemController(
			ITemplateItemService templateItemService,
			ITemplateService templateService) {
			_templateItemService = templateItemService;
			_templateService = templateService;
		}
		[HttpGet]
		public IActionResult Index(Guid id)
		{
			var model = new TemplateItemIndexViewModel()
			{
				TemplateId = id,
			};
			return View(model);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request,Guid templateId)
		{
			var items = await _templateService.Get(templateId).FirstOrDefaultAsync();
			var dataSourceResult = await items.TemplateItems.ToDataSourceResultAsync(request);
			var viewModel = new List<TemplateItemViewModel>();
			foreach (TemplateItem item in dataSourceResult.Data)
			{
				viewModel.Add(Mapper.Map<TemplateItemViewModel>(item));
			}
			dataSourceResult.Data = viewModel;
			return Json(dataSourceResult);
		}

        [HttpGet]
        public IActionResult Create(Guid id)
        {
			var model = new TemplateItemCreateViewModel()
			{
				TemplateId = id,
			};
            return View(model);
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(TemplateItemCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new TemplateItem()
				{
					TemplateId = viewModel.TemplateId,
					Index = viewModel.Index,
					Name = viewModel.Name,
				};

				try
				{
					var result = await _templateItemService.Create(dataModel);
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
				var result = await _templateItemService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.Name,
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
				var resultGet = await _templateItemService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _templateItemService.Delete(resultGet);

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
				var templateItem = await _templateItemService.Get(id).FirstOrDefaultAsync();

				var model = new TemplateItemViewModel()
				{
					Id = id,
					Name = templateItem.Name,
					Index = templateItem.Index,
					TemplateId = templateItem.TemplateId
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TemplateItemEditViewModel viewModel)
		{
			try
			{
				var templateItem = await _templateItemService.Get(viewModel.Id).FirstOrDefaultAsync();

				templateItem.Name = viewModel.Name;
				templateItem.Index = viewModel.Index;
				

				var result = await _templateItemService.Update(templateItem);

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