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
    [Service(ServiceType = typeof(IAssetRepository))]
    public class AssetRepository : Repository<Asset>, IAssetRepository
    {
        public AssetRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<Asset> Get(Guid id)
        {
            return _context.Query<Asset>()
                .Where(a => a.Id == id)
                .Include(a => a.Scenes)
                .Include(a => a.MediaAsset)
                .Include(a => a.AssetType)
                .Include(a => a.AssetLocators)
                .Include(a => a.MineTypeObj);

        }
        public override IQueryable<Asset> List()
        {
            return _context.Query<Asset>()
                .Include(a => a.Scenes)
                .Include(a => a.MediaAsset)
                .Include(a => a.AssetType)
                .Include(a => a.AssetLocators)
                .Include(a => a.MineTypeObj); 
        }
    }
}
