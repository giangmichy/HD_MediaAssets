using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class DiscountCustomerCreateViewModel
	{
		[Required]
		[Display(Name = "Customer")]
		public Guid CustomerId { get; set; }
		[Required]
		[Display(Name = "Start")]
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
