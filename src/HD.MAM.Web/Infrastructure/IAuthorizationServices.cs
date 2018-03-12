using HD.MAM.Web.StartData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HD.MAM.Web.Infrastructure
{
	public interface IAuthorizationServices
	{
		bool CheckPermission(ClaimsPrincipal user, UserPermissions permission, object resource);
	}
}
