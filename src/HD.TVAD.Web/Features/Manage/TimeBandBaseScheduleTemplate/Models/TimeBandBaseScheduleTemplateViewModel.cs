using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TimeBandBaseScheduleTemplateViewModel
	{
		public Guid Id { get; set; }
		public Guid TemplateId { get; set; }
		public Guid TimeBandBaseId { get; set; }
		public string TimeBandBaseName { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime? EndDate { get; set; }
	}
}
