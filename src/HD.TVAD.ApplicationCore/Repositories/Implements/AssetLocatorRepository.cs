using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    [Service(ServiceType = typeof(IAssetLocatorRepository))]
    public class AssetLocatorRepository : Repository<AssetLocator>, IAssetLocatorRepository
    {
        public AssetLocatorRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<AssetLocator> Get(Guid id)
        {
            return _context.Query<AssetLocator>()
                .Where(a => a.Id == id)
                .Include(a => a.MineType).Include(a => a.StorageLocation).Include(a => a.Asset);               

        }
        public override IQueryable<AssetLocator> List()
        {
            return _context.Query<AssetLocator>()
                .Include(a => a.MineType).Include(a => a.StorageLocation).Include(a => a.Asset);                
        }
    }
}
