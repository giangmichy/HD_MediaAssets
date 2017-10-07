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
	[Area("Content")]
	[Authorize]
	public class ProducerController : Controller
	{
		private IProducerService _producerService;
		public ProducerController(IProducerService producerService) {

			_producerService = producerService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
		{
			var producers = _producerService.GetAll();
			var dataSourceResult = await producers.ToDataSourceResultAsync(request);
			var viewModel = new List<ProducerViewModel>();
			foreach (Producer item in dataSourceResult.Data)
			{
				viewModel.Add(new ProducerViewModel()
				{
					Id = item.Id,
					Description = item.Description,
					Name = item.Name,
					ParentId = item.ParentId

				});
			}
			dataSourceResult.Data = viewModel;

			foreach (ProducerViewModel producer in dataSourceResult.Data)
			{
				if (!dataSourceResult.Data.Cast<ProducerViewModel>().Any(a => a.Id == producer.ParentId))
				{
					producer.ParentId = null;
				}
			}
			return Json(dataSourceResult);
		}

        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
		public async Task<IActionResult> CreateAsync(ProducerCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new Producer()
				{
					Description = viewModel.Description,
					Name = viewModel.Name,
					ParentId = viewModel.ParentId,					
				};

				try
				{
					var result = await _producerService.Create(dataModel);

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
				var product = await _producerService.Get(id).FirstOrDefaultAsync();

				var viewModel = new DeleteViewModel()
				{
					Id = product.Id,
					Name = product.Name.ToString()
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
				var block = await _producerService.Get(viewModel.Id).FirstOrDefaultAsync();

				var result = await _producerService.Delete(block);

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
				var product = await _producerService.Get(id).FirstOrDefaultAsync();

				var viewModel = new ProducerEditViewModel()
				{
					Id = product.Id,
					Description = product.Description,
					Name = product.Name,
					ParentId = product.ParentId
				};
				return View(viewModel);
			}
			catch (Exception)
			{

				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(ProducerEditViewModel viewModel)
		{

			var producer = await _producerService.Get(viewModel.Id).FirstOrDefaultAsync();

			producer.Name = viewModel.Name;
			producer.ParentId = viewModel.ParentId;
			producer.Description = viewModel.Description;

			if (ModelState.IsValid)
			{
				try
				{
					var result = await _producerService.Update(producer);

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