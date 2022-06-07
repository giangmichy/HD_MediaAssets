using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
	public class OTTViewModel
	{
		public Guid Id { get; set; }
		public DateTimeOffset? StartDate { get; set; }
		public DateTimeOffset? EndDate { get; set; }
		[Required]
		public int RunsCount { get; set; }
		[Required]
		public bool Enabled { get; set; }
	}
}
