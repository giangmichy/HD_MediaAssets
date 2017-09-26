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
    public class CustomerViewModel
    {
		
		public Guid Id { get; set; }
		[Required]
		[Display(Name = "Type")]
		public int TypeId { get; set; }
		[Display(Name = "Type Name")]
		public string TypeName { get; set; }
		[Required]
		[Display(Name = "Name")]
		public string Name { get; set; }
		[Display(Name = "Address")]
		public string Address { get; set; }

		[Display(Name = "Parent")]
		public Guid? ParentId { get; set; }
		[Required]
		[Display(Name = "Code")]
		public string Code { get; set; }
		[Display(Name = "Phone Number")]
		public string PhoneNumber { get; set; }
		[Display(Name = "Fax Number")]
		public string FaxNumber { get; set; }
		[Display(Name = "Representive Person")]
		public string RepresentivePerson { get; set; }
		[Display(Name = "Position Of Representive Person")]
		public string PositionOfRepresentivePerson { get; set; }
		[Display(Name = "Account Number")]
		public string AccountNumber { get; set; }
		[Display(Name = "Tax Number")]
		public string TaxNumber { get; set; }
	}
}
