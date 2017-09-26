using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class RetailPriceViewModel
	{
		public Guid Id { get; set; }
		[Display(Name = "Type")]
		public Guid RetailTypeId { get; set; }
		[Display(Name = "Description")]
		public string RetailTypeDescription { get; set; }
		[Display(Name = "Name")]
		public string TypeDetailName { get; set; }
		[Display(Name = "Start Date")]
		public DateTime StartDate { get; set; }
		[Display(Name = "Price")]
		public decimal Price { get; set; }
	}
}
