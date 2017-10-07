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
	public class RegisterController : Controller
	{
		private IRegisterService _registerService;
		public RegisterController(IRegisterService registerService) {

			_registerService = registerService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
		{
			var registers = _registerService.GetAll();
			var dataSourceResult = await registers.ToDataSourceResultAsync(request);
			var viewModel = new List<RegisterViewModel>();
			foreach (Register item in dataSourceResult.Data)
			{
				viewModel.Add(new RegisterViewModel()
				{
					Id = item.Id,
					Description = item.Description,
					Name = item.Name,
					Code = item.Code,

				});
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
		public async Task<IActionResult> CreateAsync(RegisterCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new Register()
				{
					Description = viewModel.Description,
					Name = viewModel.Name,
					Code = viewModel.Code,
				};

				try
				{
					var result = await _registerService.Create(dataModel);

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
				var product = await _registerService.Get(id).FirstOrDefaultAsync();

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
				var block = await _registerService.Get(viewModel.Id).FirstOrDefaultAsync();

				var result = await _registerService.Delete(block);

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
				var product = await _registerService.Get(id).FirstOrDefaultAsync();

				var viewModel = new RegisterEditViewModel()
				{
					Id = product.Id,
					Description = product.Description,
					Name = product.Name,
					Code = product.Code,
				};
				return View(viewModel);
			}
			catch (Exception)
			{

				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(RegisterEditViewModel viewModel)
		{

			var register = await _registerService.Get(viewModel.Id).FirstOrDefaultAsync();

			register.Name = viewModel.Name;
			register.Description = viewModel.Description;

			if (ModelState.IsValid)
			{
				try
				{
					var result = await _registerService.Update(register);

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