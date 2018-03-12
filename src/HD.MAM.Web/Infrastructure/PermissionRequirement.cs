using HD.MAM.Web.StartData;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MAM.Web.Infrastructure
{
	public class PermissionRequirement : IAuthorizationRequirement
	{
		public UserPermissions _permission { get; private set; }

		public PermissionRequirement(UserPermissions permission)
		{
			_permission = permission;
		}

	}
}
