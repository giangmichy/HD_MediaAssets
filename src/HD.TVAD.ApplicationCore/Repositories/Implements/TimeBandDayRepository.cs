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
	[Service(ServiceType = typeof(ITimeBandDayRepository))]
	public class TimeBandDayRepository : Repository<TimeBandDay>, ITimeBandDayRepository
	{
		public TimeBandDayRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<TimeBandDay> Get(Guid id)
		{
			return _context.Query<TimeBandDay>()
				.Where(a => a.Id == id)
				.Include(t => t.TimeBand).ThenInclude(t => t.TimeBandBase);
		}

		public override IQueryable<TimeBandDay> List()
		{
			return _context.Query<TimeBandDay>()
				.Include(t => t.TimeBand).ThenInclude(t => t.TimeBandBase);

		}
		
	}
}
