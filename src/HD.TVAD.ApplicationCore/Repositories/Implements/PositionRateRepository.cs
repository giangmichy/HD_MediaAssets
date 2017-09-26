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

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	[Service(ServiceType = typeof(IPositionRateRepository))]
	public class PositionRateRepository : Repository<PositionRate>, IPositionRateRepository
	{
		public PositionRateRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<PositionRate> Get(Guid id)
		{
			return _context.Query<PositionRate>()
				.Where(a => a.Id == id);
		}

		public override IQueryable<PositionRate> List()
		{
			return _context.Query<PositionRate>()
				.Where(p => p.TimeBandId == null)
				;

		}

		public IQueryable<PositionRate> ListIncludeTimeBand()
		{
			return _context.Query<PositionRate>()
					.Include(t => t.TimeBand)
					.ThenInclude(m => m.TimeBandBase)
				;

		}
	}
}
