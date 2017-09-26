using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class TemplateCreateViewModel
	{
		[Required]
		public string Name { get; set; }

	}
}
