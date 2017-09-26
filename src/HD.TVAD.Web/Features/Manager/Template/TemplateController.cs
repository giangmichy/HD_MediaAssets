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
	public class TemplateController : Controller
	{
		private ITemplateService _templateService;
		public TemplateController(ITemplateService templateService) {

			_templateService = templateService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request)
		{
			var blocks = _templateService.GetAll();
			var dataSourceResult = await blocks.ToDataSourceResultAsync(request);
			var viewModel = new List<TemplateViewModel>();
			foreach (Template item in dataSourceResult.Data)
			{
				viewModel.Add(Mapper.Map<TemplateViewModel>(item));
			}
			dataSourceResult.Data = viewModel;
			return Json(dataSourceResult);
		}

		[HttpGet]
		public async Task<IActionResult> GetTemplateAsync(Guid timeBandId)
		{
			var template = await _templateService.GetAll()
				.Where(s => s.TimeBandBaseScheduleTemplates
				.Any(t => (t.TimeBandBaseId == timeBandId) && (t.StartDate <= DateTime.Today)))
				.FirstOrDefaultAsync();			

			if (template != null)
			{
				var model = new TemplateForTimeBandViewModel()
				{
					Id = template.Id,
					Name = template.Name,
					TemplateItems = new List<TemplateItemViewModel>()
				};
				if (template.TemplateItems != null)
				{
					foreach (var item in template.TemplateItems.OrderBy(s => s.Index))
					{
						model.TemplateItems.Add(new TemplateItemViewModel() {
							Id = item.Id,
							Index = item.Index,
							Name = item.Name,
							TemplateId = item.TemplateId
						});
					}
				}
				return Json(model);
			}
			return Json(0);
		}
		[HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(TemplateCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new Template()
				{
					Name = viewModel.Name
				};

				try
				{
					var result = await _templateService.Create(dataModel);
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
				var result = await _templateService.Get(id).FirstOrDefaultAsync();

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
				var resultGet = await _templateService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _templateService.Delete(resultGet);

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
				var result = await _templateService.Get(id).FirstOrDefaultAsync();

				var model = new TemplateViewModel()
				{
					Id = result.Id,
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
		public async Task<IActionResult> EditAsync(TemplateEditViewModel viewModel)
		{
			try
			{
				var template = await _templateService.Get(viewModel.Id).FirstOrDefaultAsync();

				template.Name = viewModel.Name;

				var result = await _templateService.Update(template);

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