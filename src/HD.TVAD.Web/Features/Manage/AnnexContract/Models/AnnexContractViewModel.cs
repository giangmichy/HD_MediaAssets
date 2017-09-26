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
    public class AnnexContractViewModel
	{

		public Guid Id { get; set; }
		[Required]
		[Display(Name = "Customer")]
		public Guid CustomerId { get; set; }
		[Display(Name = "Customer Name")]
		public string CustomerName { get; set; }
		[Required]
		[Display(Name = "Code")]
		public string Code { get; set; }
		[Display(Name = "Contract")]
		public Guid? ContractId { get; set; }
		[Display(Name = "Booking Type")]
		[Required]
		public int BookingTypeId { get; set; }
		[Display(Name = "Booking Type Name")]
		public string BookingTypeName { get; set; }
		[Required]
		[Display(Name = "Receive Date")]
		public DateTime ReceiveDate { get; set; }

		[Required]
		[Display(Name = "Sign Date")]
		public DateTime SignDate { get; set; }
		[Display(Name = "Schedule Campaign")]
		public string ScheduleCampaign { get; set; }
		[Display(Name = "Content")]
		public string Content { get; set; }
		[Display(Name = "Sponsor Program")]
		public Guid? SponsorProgramId { get; set; }
		[Display(Name = "Sponsor Program")]
		public string SponsorProgramName { get; set; }
		[Display(Name = "Sponsor Type")]
		public int? SponsorTypeId { get; set; }
		[Display(Name = "Sponsor Type")]
		public string SponsorTypeName { get; set; }
	}
}
