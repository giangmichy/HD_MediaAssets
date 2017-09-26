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
using HD.MediaAssets.Web.StartData;

namespace HD.MediaAssets.Web.Features.Manager
{
	[Area("Manager")]
	[Authorize]
	public class ChannelController : Controller
	{
		private IChannelService _channelService;
		private ITimeBandBaseService _timeBandBaseService;
		public ChannelController(IChannelService channelService,
			ITimeBandBaseService timeBandBaseService)
		{
			_channelService = channelService;
			_timeBandBaseService = timeBandBaseService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllAsync([DataSourceRequest]DataSourceRequest request)
		{
			var channels = _channelService.GetAll();
			var dataSourceResult = await channels.ToDataSourceResultAsync(request);
			var viewModel = new List<ChannelViewModel>();
			foreach (Channel item in dataSourceResult.Data)
			{
				viewModel.Add(new ChannelViewModel() {
					Id = item.Id,
					Description = item.TimeBandBase.Description,
					Name = item.TimeBandBase.Name,
					ParentId = item.TimeBandBase.ParentId
				
				});
			}
			dataSourceResult.Data = viewModel;

			foreach (ChannelViewModel channel in dataSourceResult.Data)
			{
				if (!dataSourceResult.Data.Cast<ChannelViewModel>().Any(a => a.Id == channel.ParentId))
				{
					channel.ParentId = null;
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
		public async Task<IActionResult> CreateAsync(ChannelCreateViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				var dataModel = new Channel()
				{
					TimeBandBase = new TimeBandBase() {
						ParentId = viewModel.ParentId,
						Name  = viewModel.Name,
						Description = viewModel.Description
					}
				};
				if (!_channelService.Exist(dataModel))
				{
					try
					{
						var result = await _channelService.Create(dataModel);

						if (result > 0)
							return Json(new JsonResponse("OK", "Created!"));
						else
							return Json(new JsonResponse("ERROR", "Fail!"));
					}
					catch (Exception ex)
					{
						throw;
					}

				}
				else
				{
					return Json(new JsonResponse("ERROR", "Exist channel " + viewModel.Name));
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
				var channel = await _channelService.Get(id).FirstOrDefaultAsync();

				var viewModel = new DeleteViewModel()
				{
					Id = channel.Id,
					Name = channel.TimeBandBase.Name,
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
				var channel = await _timeBandBaseService.Get(viewModel.Id).FirstOrDefaultAsync();

				var result = await _timeBandBaseService.Delete(channel);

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
		[Authorize(Roles = "Manager_UserGroup_Permission")]
		public async Task<IActionResult> EditAsync(Guid id)
		{
			try
			{
				var channel = await _channelService.Get(id).FirstOrDefaultAsync();

				var viewModel = new ChannelEditViewModel()
				{
					Id = channel.Id,
					Name = channel.TimeBandBase.Name,
					ParentId = channel.TimeBandBase.ParentId,
					Description = channel.TimeBandBase.Description
					
				};
				return View(viewModel);
			}
			catch (Exception)
			{

				throw;
			}
		}
		[HttpPost]
		public async Task<IActionResult> EditAsync(ChannelEditViewModel viewModel)
		{

			//var channel = await _channelService.Get(viewModel.Id).FirstOrDefaultAsync();

			var dataModel = new Channel()
			{
				TimeBandBase = new TimeBandBase()
				{
					Id = viewModel.Id,
					ParentId = viewModel.ParentId,
					Name = viewModel.Name,
					Description = viewModel.Description
				}
			};

			if (ModelState.IsValid)
			{
				try
				{
					var result = await _channelService.Update(dataModel);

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
			else
			{
				return Json(ModelState);
			}
		}
	}
}