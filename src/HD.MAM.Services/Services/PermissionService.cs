using System;
using System.Collections.Generic;
using System.Text;
using HD.MAM.ApplicationCore.Entities;
using HD.MAM.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;
using HD.MAM.ApplicationCore.Entities.Security;

namespace HD.MAM.Web.Services
{
	[Service(ServiceType = typeof(IPermissionService))]
	public class PermissionService : Service<Permission, IPermissionRepository>, IPermissionService
	{
		public PermissionService(IPermissionRepository repository) : base(repository)
		{
		}
	}
}
