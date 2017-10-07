using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HD.MediaAssets.Web.Services;
using HD.MediaAssets.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.MediaAssets.ApplicationCore.Entities;
using Microsoft.EntityFrameworkCore;

namespace HD.MediaAssets.Web.Features.Manager
{
    [Area("Content")]
	[Authorize]
	public class ProductGroupController : Controller
	{
		private IProductGroupService _productGroupService;
		public ProductGroupController(IProductGroupService productGroupService) {

			_productGroupService = productGroupService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
		{
			var productGroups = _productGroupService.GetAll();
			var dataSourceResult = await productGroups.ToDataSourceResultAsync(request);
			var viewModel = new List<ProductGroupViewModel>();
			foreach (ProductGroup item in dataSourceResult.Data)
			{
				viewModel.Add(new ProductGroupViewModel()
				{
					Id = item.Id,
					Description = item.Description,
					Name = item.Name,
					Code = item.Code,
					ParentId = item.ParentId

				});
			}
			dataSourceResult.Data = viewModel;

			foreach (ProductGroupViewModel productGroup in dataSourceResult.Data)
			{
				if (!dataSourceResult.Data.Cast<ProductGroupViewModel>().Any(a => a.Id == productGroup.ParentId))
				{
					productGroup.ParentId = null;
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
		public async Task<IActionResult> CreateAsync(ProductGroupCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new ProductGroup()
				{
					Description = viewModel.Description,
					Name = viewModel.Name,
					ParentId = viewModel.ParentId,
					Code = viewModel.Code,
				};

				try
				{
					var result = await _productGroupService.Create(dataModel);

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
				var product = await _productGroupService.Get(id).FirstOrDefaultAsync();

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
				var block = await _productGroupService.Get(viewModel.Id).FirstOrDefaultAsync();

				var result = await _productGroupService.Delete(block);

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
				var product = await _productGroupService.Get(id).FirstOrDefaultAsync();

				var viewModel = new ProductGroupEditViewModel()
				{
					Id = product.Id,
					Description = product.Description,
					Name = product.Name,
					ParentId = product.ParentId,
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
		public async Task<IActionResult> EditAsync(ProductGroupEditViewModel viewModel)
		{

			var productGroup = await _productGroupService.Get(viewModel.Id).FirstOrDefaultAsync();

			productGroup.Name = viewModel.Name;
			productGroup.ParentId = viewModel.ParentId;
			productGroup.Description = viewModel.Description;

			if (ModelState.IsValid)
			{
				try
				{
					var result = await _productGroupService.Update(productGroup);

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
		[HttpGet]
		public async Task<IActionResult> GetProductGroupCodeAsync(Guid? parentId)
		{
			if (parentId.HasValue) // has parent
			{
				try
				{
					var parentProductGroup = _productGroupService.Get(parentId.Value).FirstOrDefault();
					if (parentProductGroup.InverseParent.Count > 0) // had children
					{
						var LastProductGroups = parentProductGroup.InverseParent
							.Select(a => {
								var codeElement = a.Code.Split('.');
								var stringCode = "";
								var endElement = codeElement[codeElement.Length - 1];
								var intEndElement = int.Parse(endElement);
								var nextIntEndElement = intEndElement + 1;
								for (int i = 0; i < codeElement.Length; i++)
								{
									if (i == codeElement.Length - 1)
									{
										stringCode = stringCode + '.' + nextIntEndElement.ToString();
									}
									else
									{
										if (i == 0)
										{
											stringCode = stringCode + codeElement[i];
										}
										else
										{
											stringCode = stringCode + '.' + codeElement[i];
										}
									}
								}

								return new CodeViewModel
								{
									Id = a.Id,
									StringCode = stringCode,
									Code = intEndElement
								};
							}).OrderByDescending(a => a.Code).FirstOrDefault();

						return Json(LastProductGroups.StringCode);
					}
					else // no children
					{
						return Json(parentProductGroup.Code + ".1"); // start by 1
					}


				}
				catch (Exception ex)
				{

					return Json(1);
				}
			}
			else // no parent
			{
				try
				{
					var rootLastProductGroups = await _productGroupService.GetAll()
						.Where(a => !a.Code.Contains('.')).Select(a => new CodeViewModel
						{
							Id = a.Id,
							Code = int.Parse(a.Code),
							StringCode = (int.Parse(a.Code) + 1).ToString(),
						}).OrderByDescending(a => a.Code).FirstOrDefaultAsync();

					return Json(rootLastProductGroups.StringCode);

				}
				catch (Exception ex)
				{

					return Json(1);
				}

			}
		}
	}
}