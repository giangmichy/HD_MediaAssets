using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TemplateItemViewModel
	{
		public Guid Id { get; set; }
		public Guid TemplateId { get; set; }
		public string Name { get; set; }
		public int Index { get; set; }

	}
}
