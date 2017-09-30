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
    [Service(ServiceType = typeof(IStorageLocationAccessRepository))]
    public class StorageLocationAccessRepository : Repository<StorageLocationAccess>, IStorageLocationAccessRepository
    {
        public StorageLocationAccessRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<StorageLocationAccess> Get(Guid id)
        {
            return _context.Query<StorageLocationAccess>()
                .Where(a => a.Id == id)
                .Include(a => a.StorageLocation).Include(a => a.StorageLocationAccessZones);               

        }
        public override IQueryable<StorageLocationAccess> List()
        {
            return _context.Query<StorageLocationAccess>()
                .Include(a => a.StorageLocation).Include(a => a.StorageLocationAccessZones);                
        }
    }
}
