using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class UserViewModel
	{
		public Guid UserId { get; set; }
		public string UserName { get; set; }
		public byte[] Password { get; set; }
		public string FullName { get; set; }
		public string PhoneNumber { get; set; }
		public string Email { get; set; }
		public bool Activated { get; set; }
		public bool Deleted { get; set; }

	}
}
