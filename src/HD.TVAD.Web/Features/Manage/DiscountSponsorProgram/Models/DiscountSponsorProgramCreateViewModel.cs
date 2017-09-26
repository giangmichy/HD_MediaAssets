using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class DiscountSponsorProgramCreateViewModel
	{
		[Required]
		[Display(Name = "Program")]
		public Guid ProgramId { get; set; }
		[Required]
		[Display(Name = "Start Date")]
		public DateTime StartDate { get; set; }
		[Display(Name = "End Date")]
		public DateTime? EndDate { get; set; }
		[Required]
		[Display(Name = "Rate")]
		public decimal Rate { get; set; }
		[Display(Name = "Description")]
		public string Description { get; set; }
	}
}
