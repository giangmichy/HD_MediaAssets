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
	[Service(ServiceType = typeof(IAnnexContractRepository))]
	public class AnnexContractRepository : Repository<AnnexContract>, IAnnexContractRepository
	{
		public AnnexContractRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<AnnexContract> Get(Guid id)
		{
			return _context.Query<AnnexContract>()
				.Where( a=> a.Id == id)
				.Include(a => a.Customer)
				.Include(a => a.BookingType)
				.Include(a => a.AnnexContractPartners).ThenInclude(a => a.SponsorProgram)
				.Include(a => a.AnnexContractPartners).ThenInclude(a => a.SponsorType)
				.Include(a => a.AnnexContractAssets)
				.ThenInclude(m => m.PriceTypeDetail)
				.Include(a => a.AnnexContractAssets)
				.ThenInclude(b => b.Asset);
		}

		public override IQueryable<AnnexContract> List()
		{
			return _context.Query<AnnexContract>()
				.Include(a => a.Customer)
				.Include(a => a.BookingType)
				.Include(a => a.AnnexContractPartners).ThenInclude(a => a.SponsorProgram)
				.Include(a => a.AnnexContractPartners).ThenInclude(a => a.SponsorType)
				.Include(a => a.AnnexContractAssets)
				.ThenInclude( m => m.PriceTypeDetail)
				.Include(a => a.AnnexContractAssets)
				.ThenInclude(b => b.Asset);
			
		}
		
	}
}
