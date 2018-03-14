using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using HD.Station.MediaAssets.Entities;
using HD.Station.MediaAssets.Core.Services;
using HD.Station.MediaAssets.Core.Context;

namespace HD.Station.MediaAssets.Repositories
{
    [Service(ServiceType = typeof(IAssetLocatorRepository))]
    public class AssetLocatorRepository : Repository<AssetLocator>, IAssetLocatorRepository
    {
        public AssetLocatorRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<AssetLocator> Get(Guid id)
        {
            return _context.Query<AssetLocator>()
                .Where(a => a.Id == id)
                .Include(a => a.MimeType).Include(a => a.StorageLocation).Include(a => a.Asset);               

        }
        public override IQueryable<AssetLocator> List()
        {
            return _context.Query<AssetLocator>()
                .Include(a => a.MimeType).Include(a => a.StorageLocation).Include(a => a.Asset);                
        }
    }
}
