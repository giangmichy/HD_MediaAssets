using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class SpotBooking
    {
        public Guid Id { get; set; }
        public Guid AnnexContractAssetId { get; set; }
        public Guid SpotId { get; set; }
        public int? Position { get; set; }
     //   public int? PositionApprove { get; set; }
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

        public virtual SpotApprove SpotApproves { get; set; }
        public virtual AnnexContractAsset AnnexContractAsset { get; set; }
        public virtual SpotBooking SpotBookingRequest { get; set; }
		public virtual SpotAssetByBooking SpotAssetByBookings { get; set; }
		
		public virtual ICollection<SpotBooking> InverseSpotBookingRequest { get; set; }
        public virtual Spot Spot { get; set; }
    }
}
