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
	public class TimeBandBaseScheduleTemplateController : Controller
	{
		private ITimeBandBaseScheduleTemplateService _timeBandBaseScheduleTemplateService;
		private ITemplateService _templateService;
		public TimeBandBaseScheduleTemplateController(
			ITimeBandBaseScheduleTemplateService timeBandBaseScheduleTemplateService,
			ITemplateService templateService) {
			_timeBandBaseScheduleTemplateService = timeBandBaseScheduleTemplateService;
			_templateService = templateService;
		}
		[HttpGet]
		public IActionResult Index(Guid id)
		{
			var model = new TimeBandBaseScheduleTemplateIndexViewModel()
			{
				TemplateId = id,
			};
			return View(model);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync(DataSourceRequest request,Guid templateId)
		{
			var items = await _templateService.Get(templateId).FirstOrDefaultAsync();
			var dataSourceResult = await items.TimeBandBaseScheduleTemplates.ToDataSourceResultAsync(request);
			var viewModel = new List<TimeBandBaseScheduleTemplateViewModel>();
			foreach (TimeBandBaseScheduleTemplate item in dataSourceResult.Data)
			{
				viewModel.Add(Mapper.Map<TimeBandBaseScheduleTemplateViewModel>(item));
			}
			dataSourceResult.Data = viewModel;
			return Json(dataSourceResult);
		}

        [HttpGet]
        public IActionResult Create(Guid id)
        {
			var model = new TimeBandBaseScheduleTemplateCreateViewModel()
			{
				TemplateId = id,
				StartDate = DateTime.Today,
			};
            return View(model);
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(TimeBandBaseScheduleTemplateCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new TimeBandBaseScheduleTemplate()
				{
					ScheduleTemplateId = viewModel.TemplateId,
					TimeBandBaseId = viewModel.TimeBandBaseId,
					EndDate = viewModel.EndDate,
					StartDate = viewModel.StartDate,					
				};

				try
				{
					var result = await _timeBandBaseScheduleTemplateService.Create(dataModel);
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
				var result = await _timeBandBaseScheduleTemplateService.Get(id).FirstOrDefaultAsync();

				var model = new DeleteViewModel()
				{
					Id = id,
					Name = result.TimeBandBase.Name,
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
				var resultGet = await _timeBandBaseScheduleTemplateService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _timeBandBaseScheduleTemplateService.Delete(resultGet);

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
				var result = await _timeBandBaseScheduleTemplateService.Get(id).FirstOrDefaultAsync();

				var model = new TimeBandBaseScheduleTemplateViewModel()
				{
					Id = id,
					EndDate = result.EndDate,
					StartDate = result.StartDate,
					TemplateId = result.ScheduleTemplateId,
					TimeBandBaseId = result.TimeBandBaseId
				};
				return View(model);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(TimeBandBaseScheduleTemplateEditViewModel viewModel)
		{
			try
			{
				var timeBandBaseScheduleTemplate = await _timeBandBaseScheduleTemplateService.Get(viewModel.Id).FirstOrDefaultAsync();

				timeBandBaseScheduleTemplate.TimeBandBaseId = viewModel.TimeBandBaseId;
				timeBandBaseScheduleTemplate.StartDate = viewModel.StartDate;
				timeBandBaseScheduleTemplate.EndDate = viewModel.EndDate;				

				var result = await _timeBandBaseScheduleTemplateService.Update(timeBandBaseScheduleTemplate);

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