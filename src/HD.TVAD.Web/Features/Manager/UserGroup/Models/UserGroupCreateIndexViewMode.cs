using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class UserGroupCreateIndexViewMode
	{
		public Guid ParentId { get; set; }
		public UserGroupViewModel UserGroup { get; set; }
	}
}
