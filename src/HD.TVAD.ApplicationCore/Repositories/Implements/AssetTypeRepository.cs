using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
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
                .Where(a => a.Id == id).Include(a => a.Assets).Include(a=>a.StorageLocations);

        }
        public override IQueryable<AssetType> List()
        {
            return _context.Query<AssetType>().Include(a => a.Assets).Include(a => a.StorageLocations);
        }
    }
}
