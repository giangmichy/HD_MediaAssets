using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Security;

namespace HD.MediaAssets.Web.Services
{
	[Service(ServiceType = typeof(IPermissionService))]
	public class PermissionService : Service<Permission, IPermissionRepository>, IPermissionService
	{
		public PermissionService(IPermissionRepository repository) : base(repository)
		{
		}
	}
}
