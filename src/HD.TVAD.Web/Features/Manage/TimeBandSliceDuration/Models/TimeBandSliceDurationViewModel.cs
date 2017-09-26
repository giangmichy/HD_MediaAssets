using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TimeBandSliceDurationViewModel
	{
		public Guid Id { get; set; }
		public Guid TimeBandSliceId { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		public int Duration { get; set; }

	}
}
