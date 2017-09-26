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
	[Service(ServiceType = typeof(ISpotBookingRepository))]
	public class SpotBookingRepository : Repository<SpotBooking>, ISpotBookingRepository
	{
		public SpotBookingRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<SpotBooking> Get(Guid id)
		{
			return _context.Query<SpotBooking>()
				.Where( s => s.Id == id)
				.Include(s => s.AnnexContractAsset)
				.ThenInclude(a => a.Asset)
				.Include(s => s.Spot)
				.ThenInclude(s => s.TimeBandSlice)
				.ThenInclude(d => d.TimeBand)
				.ThenInclude(e => e.TimeBandBase)
			//	.Include(s => s.SpotAssetByBookings)
				;
		}

		public override IQueryable<SpotBooking> List()
		{
			return _context.Query<SpotBooking>()
				.Include(s => s.AnnexContractAsset)
				.ThenInclude( a => a.Asset)
				.Include(s => s.Spot)
				.ThenInclude(s => s.TimeBandSlice)
				.ThenInclude(d => d.TimeBand)
				.ThenInclude(e => e.TimeBandBase)
				.Include( s => s.SpotAssetByBookings)
				;
			
		}
		
	}
}
