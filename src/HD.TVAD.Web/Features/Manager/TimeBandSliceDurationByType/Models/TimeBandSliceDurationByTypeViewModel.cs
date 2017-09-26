using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TimeBandSliceDurationByTypeViewModel
	{
		public Guid Id { get; set; }
		public Guid TimeBandSliceDurationId { get; set; }
		public int Duration { get; set; }
		public int BookingTypeId { get; set; }
		public string BookingTypeName { get; set; }

	}
}
