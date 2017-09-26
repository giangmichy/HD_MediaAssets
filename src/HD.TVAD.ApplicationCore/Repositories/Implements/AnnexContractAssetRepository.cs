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
	[Service(ServiceType = typeof(IAnnexContractAssetRepository))]
	public class AnnexContractAssetRepository : Repository<AnnexContractAsset>, IAnnexContractAssetRepository
	{
		public AnnexContractAssetRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<AnnexContractAsset> Get(Guid id)
		{
			return _context.Query<AnnexContractAsset>()
				.Where( a=> a.Id == id)
				.Include(a => a.Asset)
				.Include(a => a.SpotBookings)
			//	.ThenInclude( a=> a.SpotAssetByBookings)
				.Include(a => a.SpotBookings)
				.ThenInclude(b => b.Spot)
				.ThenInclude(c => c.TimeBandSlice)
				.ThenInclude(d => d.TimeBand)
				.ThenInclude(e => e.TimeBandBase);
		}

		public override IQueryable<AnnexContractAsset> List()
		{
			return _context.Query<AnnexContractAsset>()
				.Include(a => a.Asset)
				.Include(a => a.SpotBookings)
			//	.ThenInclude(a => a.SpotAssetByBookings)
				.Include(a => a.SpotBookings)
				.ThenInclude(b => b.Spot)
				.ThenInclude(c => c.TimeBandSlice)
				.ThenInclude(d => d.TimeBand)
				.ThenInclude(e => e.TimeBandBase);			
		}
		
	}
}
