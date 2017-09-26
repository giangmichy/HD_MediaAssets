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
	[Service(ServiceType = typeof(ISpotAssetRepository))]
	public class SpotAssetRepository : Repository<SpotAsset>, ISpotAssetRepository
	{
		public SpotAssetRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<SpotAsset> Get(Guid id)
		{
			return _context.Query<SpotAsset>()
				.Where(a => a.Id == id)
				.AsQueryable();
		}

		public override IQueryable<SpotAsset> List()
		{
			return _context.Query<SpotAsset>()
				.AsQueryable();

		}

	}
}
