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
    [Service(ServiceType = typeof(IStorageLocationAccessZoneRepository))]
    public class StorageLocationAccessZoneRepository : Repository<StorageLocationAccessZone>, IStorageLocationAccessZoneRepository
    {
        public StorageLocationAccessZoneRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<StorageLocationAccessZone> Get(Guid id)
        {
            return _context.Query<StorageLocationAccessZone>()
                .Where(a => a.Id == id)
                .Include(a => a.AccessZone).Include(a => a.StorageLocationAccess);               

        }
        public override IQueryable<StorageLocationAccessZone> List()
        {
            return _context.Query<StorageLocationAccessZone>()
                .Include(a => a.AccessZone).Include(a => a.StorageLocationAccess);                
        }
    }
}
