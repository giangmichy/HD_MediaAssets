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
using System.Data.SqlClient;

namespace HD.MediaAssets.Web.Features.Manager
{
	[Area("Manager")]
	[Authorize]
	public class SpotBlockController : Controller
	{
		private ISpotBlockService _spotBlockService;
		public SpotBlockController(ISpotBlockService spotBlockService) {

			_spotBlockService = spotBlockService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllBlockAsync([DataSourceRequest]DataSourceRequest request)
		{
			var blocks = _spotBlockService.GetAll().OrderBy(t => t.Duration);
			var dataSourceResult = await blocks.ToDataSourceResultAsync(request);
			var viewModel = new List<SpotBlockViewModel>();
			foreach (SpotBlock item in dataSourceResult.Data)
			{
				viewModel.Add(Mapper.Map<SpotBlockViewModel>(item));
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
		public async Task<IActionResult> CreateAsync(SpotBlockCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new SpotBlock()
				{
					Description = viewModel.Description,
					Duration = viewModel.Length.Value
				};

				try
				{
					var blocks = _spotBlockService.GetAll();
					
					if (blocks.Any(b => b.Duration == dataModel.Duration))
					{
						return Json(new JsonResponse("ERROR", "Exist " + dataModel.Duration + "s"));
					}

					var result = await _spotBlockService.Create(dataModel);

					if (result > 0)
						return Json(new JsonResponse("OK","Created!"));
					else
						return Json(new JsonResponse("ERROR", "Fail!"));
				}
				catch (Exception ex)
				{

					return Json(new JsonResponse("ERROR", ex.Message));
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
				var block = await _spotBlockService.Get(id).FirstOrDefaultAsync();

				var viewModel = new DeleteViewModel()
				{
					Id = block.Id,
					Name = block.Duration.ToString()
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
				var block = await _spotBlockService.Get(viewModel.Id).FirstOrDefaultAsync();

				var result = await _spotBlockService.Delete(block);

				if (result > 0)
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
				var block = await _spotBlockService.Get(id).FirstOrDefaultAsync();

				var viewModel = new SpotBlockEditViewModel()
				{
					Id = block.Id,
					Description = block.Description,
					Length = block.Duration
				};
				return View(viewModel);
			}
			catch (Exception)
			{

				throw;
			}
		}
		[HttpGet]
		public async Task<IActionResult> DetailAsync(Guid id)
		{
			try
			{
				var block = await _spotBlockService.Get(id).FirstOrDefaultAsync();

				var viewModel = new SpotBlockEditViewModel()
				{
					Id = block.Id,
					Description = block.Description,
					Length = block.Duration
				};
				return View(viewModel);
			}
			catch (Exception)
			{

				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(SpotBlockEditViewModel viewModel)
		{

			var block = await _spotBlockService.Get(viewModel.Id).FirstOrDefaultAsync();

			block.Duration = viewModel.Length.Value;
			block.Description = viewModel.Description;

			if (ModelState.IsValid)
			{
				try
				{
					var result = await _spotBlockService.Update(block);

					if (result > 0)
						return Json(new JsonResponse("OK", "Edited!"));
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