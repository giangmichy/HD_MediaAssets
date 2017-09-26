using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class SpotBookingViewModel
	{

		public Guid Id { get; set; }

		public DateTime BroadcastDate { get; set; }
		public Guid TimeBandSliceId { get; set; }
		public string TimeBandSliceName { get; set; }
		public string TimeBandName { get; set; }
		public string Description { get; set; }

		public Guid AnnexContractAssetId { get; set; }
		public Guid SpotId { get; set; }
		public int? Position { get; set; }
	//	public int? PositionApprove { get; set; }
		public DateTime BookingDate { get; set; }
		public bool? PositionCost { get; set; }
		public decimal? CardRateSet { get; set; }
		public decimal? PositionRateSet { get; set; }
		public decimal? DiscountRateSet { get; set; }
		public decimal? CardRateCalc { get; set; }
		public decimal? PositionRateCalc { get; set; }
		public decimal? DiscountRateCalc { get; set; }
		public DateTime? CalcTime { get; set; }
		public Guid? SpotBookingRequestId { get; set; }


		public Guid AssetId { get; set; }
		public string AssetCode { get; set; }


		public bool? ApprovedOnAir { get; set; }
	}
}
