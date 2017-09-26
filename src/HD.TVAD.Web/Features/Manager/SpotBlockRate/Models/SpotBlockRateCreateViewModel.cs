using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class SpotBlockRateCreateViewModel
	{
		[Required]
		[Display(Name = "SpotBlock")]
		public Guid SpotBlockId { get; set; }
		[Required]
		[Display(Name = "Start Date")]
		public DateTime StartDate { get; set; }
		[Required]
		[Display(Name = "Rate")]
		public string Rate { get; set; }
		[Display(Name = "Description")]
		public string Description { get; set; }
	}
}
