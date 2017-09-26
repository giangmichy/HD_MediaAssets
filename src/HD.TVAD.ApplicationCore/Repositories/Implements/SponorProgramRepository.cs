using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;
using Microsoft.EntityFrameworkCore;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	[Service(ServiceType = typeof(ISponorProgramRepository))]
	public class SponorProgramRepository : Repository<SponsorProgram>, ISponorProgramRepository
	{
		public SponorProgramRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<SponsorProgram> Get(Guid id)
		{
			return _context.Query<SponsorProgram>()
				.Include(s => s.InverseParent)
				.Where(s => s.Id == id);
		}

		public override IQueryable<SponsorProgram> List()
		{
			return _context.Query<SponsorProgram>()
				.Include(s => s.InverseParent);
			
		}
	}
}
