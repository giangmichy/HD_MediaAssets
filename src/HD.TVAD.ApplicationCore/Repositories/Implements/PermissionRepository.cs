using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using HD.MediaAssets.ApplicationCore.Repositories;
using Microsoft.EntityFrameworkCore;
using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Security;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	[Service(ServiceType = typeof(IPermissionRepository))]
	public class PermissionRepository : Repository<Permission>, IPermissionRepository
	{
		public PermissionRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<Permission> Get(Guid id)
		{
			return _context.Query<Permission>()
				.Where(u => u.Id == id);
		}

		public override IQueryable<Permission> List()
		{
			return _context.Query<Permission>();
		}
		
	}
}
