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
	[Service(ServiceType = typeof(ITimeBandSliceDurationRepository))]
	public class TimeBandSliceDurationRepository : Repository<TimeBandSliceDuration>, ITimeBandSliceDurationRepository
	{
		public TimeBandSliceDurationRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<TimeBandSliceDuration> Get(Guid id)
		{
			return _context.Query<TimeBandSliceDuration>()
				.Where( a=> a.Id == id)
				.Include(a => a.TimeBandSliceDurationByTypes)
				.ThenInclude( a => a.Type);
		}

		public override IQueryable<TimeBandSliceDuration> List()
		{
			return _context.Query<TimeBandSliceDuration>()
				.Include(a => a.TimeBandSliceDurationByTypes)
				.ThenInclude(a => a.Type);

		}
		
	}
}
