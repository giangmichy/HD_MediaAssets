using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class SponorProgramViewModel
	{
		public Guid Id { get; set; }
		public Guid? ParentId { get; set; }
		public string Code { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public DateTime? EndDate { get; set; }
	}
}
