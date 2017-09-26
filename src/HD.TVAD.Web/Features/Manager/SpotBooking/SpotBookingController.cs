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
	public class SpotBookingController : Controller
	{
		private ISpotBookingService _spotBookingService;
		private ISpotService _spotService;
		private IAnnexContractAssetService _annexContractAssetService;
		private IAnnexContractService _annexContractService;
		public SpotBookingController(
			ISpotBookingService spotBookingService,
			ISpotService spotService,
			IAnnexContractAssetService annexContractAssetService,
			IAnnexContractService annexContractService
			)
		{
			_spotBookingService = spotBookingService;
			_spotService = spotService;
			_annexContractAssetService = annexContractAssetService;
			_annexContractService = annexContractService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}
		[HttpGet]
		public async Task<IActionResult> IndexContractAsync(Guid id)
		{
			try
			{
				var annexContract = await _annexContractService.Get(id).FirstOrDefaultAsync();
				if (annexContract.AnnexContractPartners == null)
				{
					var viewModelContract = new SpotBookingContractIndexViewModel()
					{
						AnnexContractId = id,
						Code = annexContract.Code,
						BookingTypeId = annexContract.BookingTypeId,
						CustomerName = annexContract.Customer.Name,
						BookingTypeName = annexContract.BookingType.Name,
						ReceiveDate = annexContract.ReceiveDate,
					};
					return View(viewModelContract);

				}
				var viewModel = new SpotBookingContractIndexViewModel()
				{
					AnnexContractId = id,
					Code = annexContract.Code,
					CustomerName = annexContract.Customer.Name,
					BookingTypeId = annexContract.BookingTypeId,
					BookingTypeName = annexContract.BookingType.Name,
					ReceiveDate = annexContract.ReceiveDate,
					SignDate = annexContract.AnnexContractPartners.SignDate,
					ScheduleCampaign = annexContract.AnnexContractPartners.ScheduleCampaign,
					Content = annexContract.AnnexContractPartners.Content,
					SponsorProgramName = annexContract.AnnexContractPartners.SponsorProgram != null ? annexContract.AnnexContractPartners.SponsorProgram.Name : ""
				};
				return View(viewModel);
			}
			catch (Exception)
			{

				throw;
			}

		}
		public IActionResult IndexBooking(Guid id)
		{
			var viewModel = new SpotBookingCreateIndexViewModel()
			{
				AnnexContractAssetId = id,
				BroadcastDate = DateTime.Today,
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
			if (ModelState.IsValid)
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
								Position = viewModel.Position,
								PositionCost = viewModel.PositionCost,								
							};
							var result = await _spotBookingService.Create(spotBooking);

							if (result > 0)

								return Json(new JsonResponse("OK", "Created!"));
							else
								return Json(new JsonResponse("ERROR", "Fail!"));
						}
						else
						{
							throw new Exception();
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

						return Json(new JsonResponse("OK", "Created!"));
					else
						return Json(new JsonResponse("ERROR", "Fail!"));
				}
				return Json(-1);
			}
			else
			{
				return Json(viewModel);
			}
		}

		[HttpGet]
		public async Task<IActionResult> GetAllByAnnexContractAssetIdAsync(DataSourceRequest request,Guid annexContractAssetId)
		{
			var SpotBookings = await _spotBookingService.GetAll().Where(a => a.AnnexContractAssetId == annexContractAssetId).ToListAsync();
			
			var viewModel = new List<SpotBookingViewModel>();
			SpotBookings.Each( s => {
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
					DiscountRateSet = s.DiscountRateSet,
					ApprovedOnAir = s.SpotAssetByBookings != null ? true: false, // check if approved onair

				});
			});

			return Json(viewModel.ToDataSourceResult(request));
		}

		[HttpGet]
		public async Task<IActionResult> EditAsync(Guid id)
		{
			var spotBooking = await _spotBookingService.Get(id).FirstOrDefaultAsync();
			
			var viewModel = new SpotBookingCreateIndexViewModel()
			{
				Id = spotBooking.Id,
				AnnexContractAssetId = spotBooking.AnnexContractAssetId,
				BroadcastDate = spotBooking.Spot.BroadcastDate,
				TimeBandSliceId = spotBooking.Spot.TimeBandSliceId,
				TimeBandId = spotBooking.Spot.TimeBandSlice.TimeBandId,
				Position = spotBooking.Position,
				PositionCost = spotBooking.PositionCost.HasValue? true: false,
				
			};
			return View(viewModel);
		}

		[HttpPost]
		public async Task<IActionResult> EditAsync(SpotBookingCreateIndexViewModel viewModel)
		{
			if (ModelState.IsValid)
			{
				// create new after delete
				var resultGet = await _spotBookingService.Get(viewModel.Id).FirstOrDefaultAsync();
				var resultDelete = await _spotBookingService.Delete(resultGet);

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

								return Json(new JsonResponse("OK", "Updated!"));
							else
								return Json(new JsonResponse("ERROR", "Fail!"));
						}
						else
						{
							throw new Exception();
						}
					}
				}
				else // update spot, add spotbooking
				{
					var spotBooking = new SpotBooking()
					{
						AnnexContractAssetId = viewModel.AnnexContractAssetId,
						SpotId = spotResult.Id,
						Position = viewModel.Position,
						PositionCost = viewModel.PositionCost
					};
					spotResult.SpotBookings.Add(spotBooking);
					var result = await _spotService.Update(spotResult);

					if (result > 0)

						return Json(new JsonResponse("OK", "Updated!"));
					else
						return Json(new JsonResponse("ERROR", "Fail!"));
				}
				return Json(-1);
			}
			else
			{
				return Json(viewModel);
			}
		}

		[HttpGet]
		public async Task<IActionResult> DeleteAsync(Guid id)
		{
			try
			{
				var result = await _spotBookingService.Get(id).FirstOrDefaultAsync();

				var viewModel = new DeleteViewModel()
				{
					Id = result.Id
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
				var resultGet = await _spotBookingService.Get(viewModel.Id).FirstOrDefaultAsync();

				var resultDelete = await _spotBookingService.Delete(resultGet);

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
	}
}