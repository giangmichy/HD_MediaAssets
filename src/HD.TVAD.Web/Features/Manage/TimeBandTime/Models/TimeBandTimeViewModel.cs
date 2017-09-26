using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TimeBandTimeViewModel
	{
		public Guid Id { get; set; }
		public Guid TimeBandId { get; set; }
		[Required]
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
		[Required]
		public TimeSpan StartTimeOfDay { get; set; }
		[Required]
		public int Duration { get; set; }
		[Required]
		public TimeSpan EndTime { get; set; }
		public bool NextDay { get; set; }

	}
}
