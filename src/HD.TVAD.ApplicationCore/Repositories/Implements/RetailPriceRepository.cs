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
	[Service(ServiceType = typeof(IRetailPriceRepository))]
	public class RetailPriceRepository : Repository<RetailPrice>, IRetailPriceRepository
	{
		public RetailPriceRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<RetailPrice> Get(Guid id)
		{
			return _context.Query<RetailPrice>()
				.Where( a=> a.Id == id)
				.Include( a => a.RetailType)
				.ThenInclude(a => a.TypeDetail);
		}

		public override IQueryable<RetailPrice> List()
		{
			return _context.Query<RetailPrice>()
				.Include(a => a.RetailType)
				.ThenInclude(a => a.TypeDetail);

		}
		
	}
}
