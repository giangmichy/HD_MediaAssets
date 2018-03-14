using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station.MediaAssets.Repositories;
using HD.Station.MediaAssets.Entities;
using HD.Station;
using HD.Station.MediaAssets.Core.Services;
using HD.Station.MediaAssets.Core.Context;

namespace HD.Station.MediaAssets.Repositories
{
    [Service(ServiceType = typeof(IStorageLocationRepository))]
    public class StorageLocationRepository : Repository<StorageLocation>, IStorageLocationRepository
    {
        public StorageLocationRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<StorageLocation> Get(Guid id)
        {
            return _context.Query<StorageLocation>()
                .Where(a => a.Id == id)
                .Include(a => a.AssetLocators)
            .Include(a => a.AssetType).Include(a => a.Storage).Include(a => a.StorageLocationAccesses);

        }
        public override IQueryable<StorageLocation> List()
        {
            return _context.Query<StorageLocation>()
                .Include(a => a.AssetLocators)
            .Include(a => a.AssetType).Include(a => a.Storage).Include(a => a.StorageLocationAccesses);
        }
    }
}
