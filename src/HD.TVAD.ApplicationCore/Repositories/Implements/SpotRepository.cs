using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	[Service(ServiceType = typeof(ISpotRepository))]
	public class SpotRepository : Repository<Spot>, ISpotRepository
	{
		public SpotRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<Spot> Get(Guid id)
		{
			return _context.Query<Spot>()
				.Where( s => s.Id == id)
				.Include(a => a.TimeBandSlice)
				.ThenInclude(a => a.TimeBand)
				.ThenInclude(a => a.TimeBandBase)
				.Include(a => a.SpotBookings)
				.ThenInclude(a => a.AnnexContractAsset).ThenInclude(a => a.AnnexContract)
				.Include(a => a.SpotBookings).ThenInclude(a => a.AnnexContractAsset).ThenInclude(a => a.Asset)
				.Include(a => a.SpotAssets).ThenInclude(a => a.SpotAssetByBookings)
				.Include(a => a.SpotAssets).ThenInclude(a => a.SpotAssetByAssets).ThenInclude(t => t.Asset);
		}
		public Task<Spot> Get(Spot spot)
		{
			return _context.Query<Spot>()
				.Where(a => a.BroadcastDate == spot.BroadcastDate && a.TimeBandSliceId == spot.TimeBandSliceId)
				.FirstOrDefaultAsync();
		}

		public override IQueryable<Spot> List()
		{
			return _context.Query<Spot>()
				.Include(a => a.TimeBandSlice)
				.ThenInclude(a => a.TimeBand)
				.ThenInclude(a => a.TimeBandBase)
				.Include(a => a.SpotBookings)
				.ThenInclude(a => a.AnnexContractAsset)
				.ThenInclude(a => a.Asset)
				.Include(a => a.SpotAssets).ThenInclude(a => a.SpotAssetByBookings)
				.Include(a => a.SpotAssets).ThenInclude(a => a.SpotAssetByAssets).ThenInclude(t => t.Asset);
		}
	}
}
