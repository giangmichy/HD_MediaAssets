using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class Spot
    {
        public Spot()
        {
            SpotBookings = new HashSet<SpotBooking>();
			SpotAssets = new HashSet<SpotAsset>();
		}

        public Guid Id { get; set; }
        public DateTime BroadcastDate { get; set; }
        public Guid TimeBandSliceId { get; set; }
        public string Description { get; set; }

        public virtual ICollection<SpotBooking> SpotBookings { get; set; }
        public virtual TimeBandSlice TimeBandSlice { get; set; }
		public virtual ICollection<SpotAsset> SpotAssets { get; set; }
		
	}
}
