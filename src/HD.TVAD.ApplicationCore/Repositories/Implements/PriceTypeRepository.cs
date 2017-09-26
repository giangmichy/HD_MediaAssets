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
	[Service(ServiceType = typeof(IPriceTypeRepository))]
	public class PriceTypeRepository : TypeRepository<PriceType>, IPriceTypeRepository
	{
		public PriceTypeRepository(IDataContext context) : base(context)
		{
		}
		public override IQueryable<PriceType> List()
		{
			return _context.Query<PriceType>();
		}
	}
}
