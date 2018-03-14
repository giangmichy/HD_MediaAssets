using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.MediaAssets.Entities;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station.MediaAssets.Repositories;
using HD.Station;
using HD.Station.MediaAssets.Core.Services;
using HD.Station.MediaAssets.Core.Context;

namespace HD.Station.MediaAssets.Repositories
{
    [Service(ServiceType = typeof(IAssetTypeRepository))]
    public class AssetTypeRepository : Repository<AssetType>, IAssetTypeRepository
    {
        public AssetTypeRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<AssetType> Get(Guid id)
        {
            return _context.Query<AssetType>()
                .Where(a => a.Id == id).Include(a => a.Assets).Include(a => a.StorageLocations);

        }
        public override IQueryable<AssetType> List()
        {
            return _context.Query<AssetType>().Include(a => a.Assets).Include(a => a.StorageLocations);
        }
    }
}
