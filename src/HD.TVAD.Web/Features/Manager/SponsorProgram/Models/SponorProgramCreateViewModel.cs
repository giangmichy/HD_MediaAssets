using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class SponorProgramCreateViewModel
	{
		public Guid Id { get; set; }
		[Display(Name = "Parent")]
		public Guid? ParentId { get; set; }
		[Required]
		[Display(Name = "Code")]
		public string Code { get; set; }
		[Required]
		[Display(Name = "Name")]
		public string Name { get; set; }
		[Display(Name = "Description")]
		public string Description { get; set; }
		[Display(Name = "End Date")]
		public DateTime? EndDate { get; set; }
	}
}
