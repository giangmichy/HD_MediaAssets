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
	[Service(ServiceType = typeof(ITimeBandBaseScheduleTemplateRepository))]
	public class TimeBandBaseScheduleTemplateRepository : Repository<TimeBandBaseScheduleTemplate>, ITimeBandBaseScheduleTemplateRepository
	{
		public TimeBandBaseScheduleTemplateRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<TimeBandBaseScheduleTemplate> Get(Guid id)
		{
			return _context.Query<TimeBandBaseScheduleTemplate>()
				.Where( a=> a.Id == id)
				.Include(a => a.TimeBandBase);
		}

		public override IQueryable<TimeBandBaseScheduleTemplate> List()
		{
			return _context.Query<TimeBandBaseScheduleTemplate>()
				.Include(a => a.TimeBandBase);

		}
		
	}
}
