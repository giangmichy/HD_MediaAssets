using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TimeBandSliceDurationByTypeEditViewModel
	{
		[Required]
		public Guid Id { get; set; }
		[Required]
		public Guid TimeBandSliceDurationId { get; set; }
		[Required]
		public int Duration { get; set; }
		[Required]
		public int BookingTypeId { get; set; }

	}
}
