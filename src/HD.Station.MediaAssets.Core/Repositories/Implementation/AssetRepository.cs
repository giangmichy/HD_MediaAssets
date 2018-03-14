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
                .Include(a => a.MimeTypeObj);

        }
        public override IQueryable<Asset> List()
        {
            return _context.Query<Asset>()
                .Include(a => a.Scenes)
                .Include(a => a.MediaAsset)
                .Include(a => a.AssetType)
                .Include(a => a.AssetLocators)
                .Include(a => a.MimeTypeObj);
        }
    }
}
