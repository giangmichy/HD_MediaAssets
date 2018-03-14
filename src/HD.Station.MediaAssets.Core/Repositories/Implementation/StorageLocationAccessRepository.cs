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
    [Service(ServiceType = typeof(IStorageLocationAccessRepository))]
    public class StorageLocationAccessRepository : Repository<StorageLocationAccess>, IStorageLocationAccessRepository
    {
        public StorageLocationAccessRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<StorageLocationAccess> Get(Guid id)
        {
            return _context.Query<StorageLocationAccess>()
                .Where(a => a.Id == id)
                .Include(a => a.StorageLocation).Include(a => a.StorageLocationAccessZones).Include(a => a.StorageLocationAccessType);               

        }
        public override IQueryable<StorageLocationAccess> List()
        {
            return _context.Query<StorageLocationAccess>()
                .Include(a => a.StorageLocation).Include(a => a.StorageLocationAccessZones).Include(a => a.StorageLocationAccessType);                
        }
    }
}
