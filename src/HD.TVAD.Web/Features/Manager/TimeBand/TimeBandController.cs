using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Newtonsoft.Json;
using HD.MediaAssets.Web.Services;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.Web.Models;
using HD.MediaAssets.Web.Infrastructure;
using System.Net;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace HD.MediaAssets.Web.Features.Manager.TimeBands
{
	[Area("Manager")]
	[Authorize]
	public class TimeBandController : Controller
    {
		private ITimeBandService _timeBandService;
		private IChannelService _channelService;
		private ITimeBandBaseService _timeBandBaseService;

		public TimeBandController(ITimeBandService timeBandService
			, IChannelService channelService
			,ITimeBandBaseService timeBandBaseService)
		{
			_timeBandService = timeBandService;
			_channelService = channelService;
			_timeBandBaseService = timeBandBaseService;
		}
		public IActionResult Index() {

			return View();
		}

		[HttpGet]
		public async Task<IActionResult> GetAllTimeBand([DataSourceRequest]DataSourceRequest request)
		{
			try
			{
				var time_band = _timeBandService.GetAll().OrderBy(t => t.TimeBandBase.Name);

				var model = new List<TimeBandViewModel>();

				foreach (var tb in time_band)
				{
					model.Add(Mapper.Map<TimeBandViewModel>(tb));
				}

				return Json(await model.ToDataSourceResultAsync(request));

			}
			catch (Exception ex)
			{
				return new JsonErrorResult(ex.Message, HttpStatusCode.InternalServerError);
				//throw;
			}
		}

		[HttpGet]
		public async Task<IActionResult> Create()
		{
			var dayOffWeedInt = 127;
			var dayOfWeek = (VisibleDayOfWeek)dayOffWeedInt;


			var today = DateTime.Today;
			var model = new TimeBandCreateIndexViewModel()
			{
				Name = "A",
				TimeBandDescription = new TimeBandDescriptionViewModel()
				{
					StartDate = today,
				},
				TimeBandDay = new TimeBandDayViewModel()
				{
					StartDate = today,
					DayOfWeekView = TimeBandUtil.ConvertDayOfWeekEnumToDayOfWeekViewModel(dayOfWeek),
				},
				TimeBandTime = new TimeBandTimeViewModel()
				{
					StartDate = today,
				//	StartTimeOfDay = DateTime.Now.TimeOfDay,
				},
				
			};
			return View(model);
		}

		[HttpGet]
		public async Task<IActionResult> Detail(Guid id)
		{

			var timeband = await _timeBandService.Get(id).FirstOrDefaultAsync();

			var model = Mapper.Map<TimeBandViewModel>(timeband);

			var dayOfWeek = (VisibleDayOfWeek)model.DayOfWeeks;

			model.TimeBandDay = new TimeBandDayViewModel()
			{
				DayOfWeekView = TimeBandUtil.ConvertDayOfWeekEnumToDayOfWeekViewModel(dayOfWeek),
			};

			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> Create(TimeBandCreateIndexViewModel viewModel)
		{

			if (ModelState.IsValid)
			{
				var today = DateTime.Today;
				var timeBandId = Guid.NewGuid();
				var timebandDescription = viewModel.TimeBandDescription;
				var timebandDay = viewModel.TimeBandDay;
				var timebandTime = viewModel.TimeBandTime;
				var dayOfWeeks = viewModel.TimeBandDay.DayOfWeekView;
				var dayOfWeekInt = TimeBandUtil.ConvertDayOfWeekViewToSumInt(dayOfWeeks);

				var timeBand = new TimeBand()
				{
					Id = timeBandId,
					TimeBandBase = new TimeBandBase()
					{
						Id = timeBandId,
						Name = viewModel.Name,
						ParentId = viewModel.ParentId,
						Description = viewModel.Description
					}					
				};
				timeBand.TimeBandDescriptions.Add(new TimeBandDescription() {
					StartDate = today,
					Description = timebandDescription.Description,
					TimeBandId = timeBandId
				});
				timeBand.TimeBandDays.Add(new TimeBandDay()
				{
					StartDate = today,
					DayOfWeeks = dayOfWeekInt,
					TimeBandId = timeBandId
				});
				timeBand.TimeBandTimes.Add(new TimeBandTime()
				{
					StartDate = today,
					StartTimeOfDay = timebandTime.StartTimeOfDay,
					Duration = TimeBandUtil.ConvertDurationTimeToInt(viewModel.TimeBandTime.StartTimeOfDay, viewModel.TimeBandTime.EndTime, viewModel.TimeBandTime.NextDay),					
					TimeBandId = timeBandId
				});
				try
				{
					var result = await _timeBandService.Create(timeBand);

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
		public async Task<IActionResult> Edit(Guid id)
		{
			var timeband = await _timeBandService.Get(id).FirstOrDefaultAsync();
			var model = new TimeBandEditViewModel(){
				Id = timeband.Id,
				ParentId = timeband.TimeBandBase.ParentId,
				Description = timeband.TimeBandBase.Description,
				Name  = timeband.TimeBandBase.Name
			};
			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> Edit(TimeBandEditViewModel viewModel)
		{
			var timeBand = await _timeBandService.Get(viewModel.Id).FirstOrDefaultAsync();

			timeBand.TimeBandBase.Name = viewModel.Name;
			timeBand.TimeBandBase.ParentId = viewModel.ParentId;
			timeBand.TimeBandBase.Description = viewModel.Description;
			

			if (ModelState.IsValid)
			{
				try
				{
					var result = await _timeBandService.Update(timeBand);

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
		public async Task<IActionResult> Delete(Guid id)
		{
			var model = new TimeBandDeleteIndexViewModel
			{
				Id = id,
			};

			return View(model);
		}
		[HttpPost]
		public async Task<IActionResult> Delete(TimeBandDeleteIndexViewModel viewModel)
		{
			try
			{
				var timeband = await _timeBandBaseService.Get(viewModel.Id).FirstOrDefaultAsync();

				var result = await _timeBandBaseService.Delete(timeband);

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
		public async Task<IActionResult> LoadTimeBandSlice(Guid id)
		{
			var model = new TimeBandSliceIndexViewModel()
			{
				TimeBandId = id,
			};
			return View(model);
		}
		

		[HttpGet]
		public async Task<IActionResult> CreateTimeBandSlice(Guid id)
		{
			var model = new TimeBandSliceCreateViewModel()
			{
				TimeBandId = id,
			};
			return View(model);
		}

		[HttpPost]
		public async Task<IActionResult> CreateTimeBandSlice(TimeBandSliceCreateViewModel viewModel)
		{
			var timeband = await _timeBandService.Get(viewModel.TimeBandId).FirstOrDefaultAsync();
			
			var timeBandSlice = new TimeBandSlice()
			{
				Name = viewModel.Name,
				TimeBandId = viewModel.TimeBandId
			};
			timeband.TimeBandSlices.Add(timeBandSlice);

			var result = await _timeBandService.Update(timeband);

			if (result > 0)
			{
				return Json(new JsonResult(new { Result = "OK", Message = "Created!" }));
			}
			else
			{
				throw new Exception();
			}
		}


		[HttpGet]
		public async Task<IActionResult> GetAllTimeBandSliceByTimeBandId(DataSourceRequest request, Guid TimeBandId)
		{

			var timeBand = await _timeBandService.Get(TimeBandId).FirstOrDefaultAsync();
			var viewModel = new List<TimeBandSliceViewModel>();
			if (timeBand.TimeBandSlices !=null)
			{
				timeBand.TimeBandSlices.Each(t => {
					viewModel.Add(new TimeBandSliceViewModel() {
						Id = t.Id,
						Name = t.Name
					});
				});
			}


			return Json(viewModel.ToDataSourceResult(request));
		}
	}
}