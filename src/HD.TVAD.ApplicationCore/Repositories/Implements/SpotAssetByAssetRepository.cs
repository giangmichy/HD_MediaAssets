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
	[Service(ServiceType = typeof(ISpotAssetByAssetRepository))]
	public class SpotAssetByAssetRepository : Repository<SpotAssetByAsset>, ISpotAssetByAssetRepository
	{
		public SpotAssetByAssetRepository(IDataContext context) : base(context)
		{
		}

		public override IQueryable<SpotAssetByAsset> Get(Guid id)
		{
			return _context.Query<SpotAssetByAsset>()
				.Where( a=> a.Id == id);
		}

		public override IQueryable<SpotAssetByAsset> List()
		{
			return _context.Query<SpotAssetByAsset>();
			
		}
		
	}
}
