using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Security;
using HD.MediaAssets.ApplicationCore.Repositories.Security;
using HD.MediaAssets.ApplicationCore.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace HD.MediaAssets.ApplicationCore.Repositories.Security
{
    [Service(ServiceType = typeof(IUserRepository))]
	public class UserRepository : Repository<User>, IUserRepository
	{
		public UserRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<User> Get(Guid id)
		{
			return _context.Query<User>()
				.Where(u => u.Id == id)
				.Include(u => u.GroupUsers)
				.ThenInclude(g => g.Group);
		}

		public override IQueryable<User> List()
		{
			return _context.Query<User>();
		}
		
	}
}
