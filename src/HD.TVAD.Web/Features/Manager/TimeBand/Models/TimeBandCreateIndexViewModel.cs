using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TimeBandCreateIndexViewModel
	{
		[Required]
		[Display(Name = "Name")]
		public string Name { get; set; }
		[Display(Name = "Description")]
		public string Description { get; set; }
		[Required]
		[Display(Name = "Parent")]
		public Guid? ParentId { get; set; }
		[Required]
		public TimeBandDescriptionViewModel TimeBandDescription { get; set; }
		[Required]
		public TimeBandDayViewModel TimeBandDay { get; set; }
		[Required]
		public TimeBandTimeViewModel TimeBandTime { get; set; }

	}
}
