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
    public class CustomerCodeViewModel
    {
		
		public Guid Id { get; set; }
		[Display(Name = "Code")]
		public int Code { get; set; }
		public string StringCode { get; set; }
	}
}
