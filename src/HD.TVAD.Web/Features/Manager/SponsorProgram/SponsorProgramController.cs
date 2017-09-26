using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.MediaAssets.Web.Services;
using HD.MediaAssets.Web.Models;
using HD.MediaAssets.ApplicationCore.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace HD.MediaAssets.Features.Manager.TimePeriod
{
	[Area("Manager")]
	[Authorize]
	public class SponsorProgramController : Controller
    {
		public ISponorProgramService _sponorProgramService;

		public SponsorProgramController(ISponorProgramService sponorProgramService) {

			_sponorProgramService = sponorProgramService;
		}
		public async Task<IActionResult> Index() {
			return View();
		}
		[HttpGet]
		public async Task<IActionResult> GetAllSponsorProgram([DataSourceRequest]DataSourceRequest request)
		{
			try
			{
				var sponorPrograms = _sponorProgramService.GetAll().OrderBy(s => s.Code);

				var model = new List<SponorProgramViewModel>();

				foreach (var c in sponorPrograms)
				{
					model.Add(new SponorProgramViewModel()
					{
						Id = c.Id,
						Name = c.Name,
						Code = c.Code,
						EndDate = c.EndDate,
						ParentId = c.ParentId,
						Description = c.Description
					});
				}
				return Json(await model.ToDataSourceResultAsync(request));

			}
			catch (Exception)
			{

				throw;
			}
		}

		[HttpGet]
		public IActionResult Create()
		{

			return View();
		}
		[HttpPost]
		public async Task<IActionResult> CreateAsync(SponorProgramCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new SponsorProgram()
				{
					Code = viewModel.Code,
					Description = viewModel.Description,
					EndDate = viewModel.EndDate,
					Name = viewModel.Name,
					ParentId = viewModel.ParentId,
					
				};


				try
				{
					var result = await _sponorProgramService.Create(dataModel);

					if (result > 0)
						return Json(new JsonResponse("OK", "Created!"));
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
				var result = await _sponorProgramService.Get(id).FirstOrDefaultAsync();

				var viewModel = new DeleteViewModel()
				{
					Id = result.Id,
					Name = result.Name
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
				var resultGet = await _sponorProgramService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _sponorProgramService.Delete(resultGet);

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
				var result = await _sponorProgramService.Get(id).FirstOrDefaultAsync();

				var viewModel = new SponorProgramEditViewModel()
				{
					Id = result.Id,
					Name = result.Name,
					Code = result.Code,
					Description = result.Description,
					EndDate = result.EndDate,
					ParentId = result.ParentId
				};
				return View(viewModel);
			}
			catch (Exception)
			{
				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(SponorProgramEditViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				try
				{
					var sponsorProgram = await _sponorProgramService.Get(viewModel.Id).FirstOrDefaultAsync();

					sponsorProgram.ParentId = viewModel.ParentId;
					sponsorProgram.Name = viewModel.Name;
					sponsorProgram.Code = viewModel.Code;
					sponsorProgram.EndDate = viewModel.EndDate;
					sponsorProgram.Description = viewModel.Description;

					var resultUpdate  = await _sponorProgramService.Update(sponsorProgram);

					if (resultUpdate > 0)
						return Json(new JsonResponse("OK", "Updated!"));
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
		public async Task<IActionResult> GetProgramCodeAsync(Guid? parentId)
		{
			if (parentId.HasValue) // has parent
			{
				try
				{
					var parentProgram = _sponorProgramService.Get(parentId.Value).FirstOrDefault();
					if (parentProgram.InverseParent.Count > 0) // had children
					{
						var LastCustomers = parentProgram.InverseParent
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

								return new CustomerCodeViewModel
								{
									Id = a.Id,
									StringCode = stringCode,
									Code = intEndElement
								};
							}).OrderByDescending(a => a.Code).FirstOrDefault();

						return Json(LastCustomers.StringCode);
					}
					else // no children
					{
						return Json(parentProgram.Code + ".1"); // start by 1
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
					var rootLastProgram = await _sponorProgramService.GetAll()
						.Where(a => !a.Code.Contains('.')).Select(a => new CustomerCodeViewModel
						{
							Id = a.Id,
							Code = int.Parse(a.Code),
							StringCode = (int.Parse(a.Code) + 1).ToString(),
						}).OrderByDescending(a => a.Code).FirstOrDefaultAsync();

					return Json(rootLastProgram.StringCode);

				}
				catch (Exception ex)
				{

					return Json(1);
				}

			}
		}

	}
}