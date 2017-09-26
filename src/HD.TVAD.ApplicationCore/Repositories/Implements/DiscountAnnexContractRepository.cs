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
	[Service(ServiceType = typeof(IDiscountAnnexContractRepository))]
	public class DiscountAnnexContractRepository : Repository<DiscountAnnexContract>, IDiscountAnnexContractRepository
	{
		public DiscountAnnexContractRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<DiscountAnnexContract> Get(Guid id)
		{
			return _context.Query<DiscountAnnexContract>()
				.Where(d => d.Id == id)
				.Include(c => c.AnnexContract)
				.ThenInclude(c => c.AnnexContract);
		}

		public override IQueryable<DiscountAnnexContract> List()
		{
			return _context.Query<DiscountAnnexContract>()
				.Include(c => c.AnnexContract)
				.ThenInclude(c => c.AnnexContract);
		}
		
	}
}
