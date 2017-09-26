using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
	public class RetailPriceCreateViewModel
	{
		[Required]
		[Display(Name = "Type")]
		public Guid RetailTypeId { get; set; }
		[Required]
		[Display(Name = "Start Date")]
		public DateTime StartDate { get; set; }
		[Required]
		[Display(Name = "Price")]
		public decimal Price { get; set; }
	}
}
