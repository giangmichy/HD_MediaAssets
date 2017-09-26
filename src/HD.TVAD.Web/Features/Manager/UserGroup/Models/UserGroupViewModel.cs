using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Entities.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class UserGroupViewModel
	{
		public Guid id { get; set; }
		
		public string UserGroupName { get; set; }

		public string UserGroupDescription { get; set; }

		public Guid? parentId { get; set; }

		public Group UserGroupParent { get; set; }

	}
}
