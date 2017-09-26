using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TimeBandBaseScheduleTemplateEditViewModel
	{
		[Required]
		public Guid Id { get; set; }
		[Required]
		public Guid TemplateId { get; set; }
		[Required]
		public Guid TimeBandBaseId { get; set; }
		[Required]
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
	}
}
