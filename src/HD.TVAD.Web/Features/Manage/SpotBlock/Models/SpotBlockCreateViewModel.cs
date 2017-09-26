using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class SpotBlockCreateViewModel
	{
		[Required(ErrorMessage = "This field is required"), Display(Name = "Length")]
		public int? Length { get; set; }
		[Display(Name = "Description")]
		public string Description { get; set; }

	}
}
