using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TimeBandPriceEditViewModel
	{
		[Required]
		public Guid Id { get; set; }
		[Required]
		[Display(Name = "TimeBand")]
		public Guid TimeBandId { get; set; }
		[Required]
		[Display(Name = "Block")]
		public Guid? SpotBlockId { get; set; }
		[Required]
		[Display(Name = "Start Date")]
		public DateTime StartDate { get; set; }
		[Required]
		[Display(Name = "Price")]
		public decimal Price { get; set; }
	}
}
