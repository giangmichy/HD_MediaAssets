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
    public class AnnexContractCreateViewModel
	{

		public Guid Id { get; set; }
		[Required]
		public Guid CustomerId { get; set; }
		public string CustomerName { get; set; }
		[Required]
		public string Code { get; set; }
		public Guid? ContractId { get; set; }
		[Required]
		public int BookingTypeId { get; set; }
		public string BookingName { get; set; }
		[Required]
		public DateTime ReceiveDate { get; set; }

		[Required]
		public DateTime SignDate { get; set; }
		public string ScheduleCampaign { get; set; }
		public string Content { get; set; }
		public Guid? SponsorProgramId { get; set; }
		public string SponsorProgramName { get; set; }
		public int? SponsorTypeId { get; set; }
		public string SponsorTypeName { get; set; }
	}
}
