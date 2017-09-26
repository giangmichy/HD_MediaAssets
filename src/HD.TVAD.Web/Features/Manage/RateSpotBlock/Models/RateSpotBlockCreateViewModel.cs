using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class RateSpotBlockCreateViewModel
	{
		[Required]
		[Display(Name = "Name")]
		public string Name { get; set; }
		[Required]
		[Display(Name = "Type")]
		public int TypeId { get; set; }
		[Required]
		[Display(Name = "Block")]
		public Guid SpotBlockId { get; set; }
		[Display(Name = "Rate")]
		public decimal Rate { get; set; }
	}
}
