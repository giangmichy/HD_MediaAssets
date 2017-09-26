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
	public class RetailSpotBookingController : Controller
	{
		private ISpotBookingService _spotBookingService;
		private ISpotService _spotService;
		private IAnnexContractAssetService _annexContractAssetService;
		public RetailSpotBookingController(
			ISpotBookingService spotBookingService,
			ISpotService spotService,
			IAnnexContractAssetService annexContractAssetService
			)
		{
			_spotBookingService = spotBookingService;
			_spotService = spotService;
			_annexContractAssetService = annexContractAssetService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}
		public IActionResult IndexBooking(Guid id)
		{
			var viewModel = new SpotBookingIndexViewModel()
			{
				AnnexContractAssetId = id,
			};
			return View(viewModel);
		}

		[HttpGet]
		public IActionResult Create(Guid id)
		{
			var viewModel = new SpotBookingCreateIndexViewModel()
			{
				AnnexContractAssetId = id,
				BroadcastDate = DateTime.Today
			};
			return View(viewModel);
		}

		[HttpPost]
		public async Task<IActionResult> CreateAsync(SpotBookingCreateIndexViewModel viewModel)
		{
			var spot = new Spot()
			{
				BroadcastDate = viewModel.BroadcastDate,
				TimeBandSliceId = viewModel.TimeBandSliceId
			};
			var spotResult = await _spotService.CheckExistSpot(spot);
			if (spotResult == null)
			{
				 var createResult = await _spotService.Create(spot);
				if (createResult > 0) // create
				{
					var _spot = await _spotService.CheckExistSpot(spot); // get again
					if (_spot != null) 
					{ //TODO: create booking auto from EF without create spot
						var spotBooking = new SpotBooking()
						{
							AnnexContractAssetId = viewModel.AnnexContractAssetId,
							SpotId = _spot.Id,
							Position = viewModel.Position
						};
						var result = await _spotBookingService.Create(spotBooking);
						if (result > 0)
						{
							return Json(viewModel);
						}
						else
						{
							throw new Exception();
						}
					}
				}
			}
			else // update spot, add spotbooking
			{
				var spotBooking = new SpotBooking()
				{
					AnnexContractAssetId = viewModel.AnnexContractAssetId,
					SpotId = spotResult.Id,
					Position = viewModel.Position
				};
				spotResult.SpotBookings.Add(spotBooking);
				var result = await _spotService.Update(spotResult);
				if (result > 0)
				{
					return Json(viewModel);
				}
				else
				{
					throw new Exception();
				}
			}
			return Json(-1);
		}

		[HttpGet]
		public async Task<IActionResult> GetAllByAnnexContractAssetIdAsync(DataSourceRequest request,Guid id)
		{
			var annexContracAsset = await _annexContractAssetService.Get(id).FirstOrDefaultAsync();

			var spotBookings = annexContracAsset.SpotBookings;
			var viewModel = new List<SpotBookingViewModel>();
			spotBookings.Each( s => {
				viewModel.Add(new SpotBookingViewModel() {
					Id = s.Id,
					AnnexContractAssetId = s.AnnexContractAssetId,
					BookingDate = s.BookingDate,
					BroadcastDate = s.Spot.BroadcastDate,
					TimeBandSliceId = s.Spot.TimeBandSliceId,
					TimeBandSliceName = s.Spot.TimeBandSlice.Name,
					TimeBandName = s.Spot.TimeBandSlice.TimeBand.TimeBandBase.Name,
					Position = s.Position,
					PositionCost = s.PositionCost,
					AssetCode = s.AnnexContractAsset.Asset.Code,
					CardRateSet = s.CardRateSet,
					DiscountRateSet = s.DiscountRateSet

				});
			});

			return Json(viewModel.ToDataSourceResult(request));
		}												   
	}
}