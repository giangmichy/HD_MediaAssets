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
    [Service(ServiceType = typeof(IStorageLocationAccessZoneRepository))]
    public class StorageLocationAccessZoneRepository : Repository<StorageLocationAccessZone>, IStorageLocationAccessZoneRepository
    {
        public StorageLocationAccessZoneRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<StorageLocationAccessZone> Get(Guid id)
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
