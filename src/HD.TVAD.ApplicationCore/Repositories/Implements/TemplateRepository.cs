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
	[Service(ServiceType = typeof(ITemplateRepository))]
	public class TemplateRepository : Repository<Template>, ITemplateRepository
	{
		public TemplateRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<Template> Get(Guid id)
		{
			return _context.Query<Template>()
				.Where( a=> a.Id == id)
				.Include( a=> a.TimeBandBaseScheduleTemplates)
				.ThenInclude(a => a.TimeBandBase)
				.Include( a => a.TemplateItems);
		}

		public override IQueryable<Template> List()
		{
			return _context.Query<Template>()
				.Include(a => a.TimeBandBaseScheduleTemplates)
				.ThenInclude(a => a.TimeBandBase)
				.Include(a => a.TemplateItems);

		}
		
	}
}
