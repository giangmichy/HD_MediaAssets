using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections;
using HD.MediaAssets.ApplicationCore.Entities;

namespace HD.MediaAssets.Web.Models
{
    public class RetailContractViewModel
	{
		[Required]
		public Guid Id { get; set; }
		[Required]
		[Display(Name = "Customer")]
		public Guid CustomerId { get; set; }
		[Required]
		[Display(Name = "Code")]
		public string Code { get; set; }
		[Display(Name = "Contract")]
		public Guid? ContractId { get; set; }
		[Required]
		[Display(Name = "BookingType")]
		public int BookingTypeId { get; set; }
		[Required]
		[Display(Name = "Receive Date")]
		public DateTime ReceiveDate { get; set; }
	}
}
