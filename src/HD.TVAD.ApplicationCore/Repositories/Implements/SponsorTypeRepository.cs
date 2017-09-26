using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	[Service(ServiceType = typeof(ISponsorTypeRepository))]
	public class SponsorTypeRepository : TypeRepository<SponsorType>, ISponsorTypeRepository
	{
		public SponsorTypeRepository(IDataContext context) : base(context)
		{
		}
		public override IQueryable<SponsorType> List()
		{
			return _context.Query<SponsorType>();
		}
	}
}
