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
    [Service(ServiceType = typeof(IAccessZoneRepository))]
    public class StorageAccessZoneRepository : Repository<AcessZone>, IAccessZoneRepository
    {
        public StorageAccessZoneRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<AcessZone> Get(Guid id)
        {
            return _context.Query<AcessZone>()
                .Where(a => a.Id == id)
                .Include(a => a.StorageLocationAccessZones);               

        }
        public override IQueryable<AcessZone> List()
        {
            return _context.Query<AcessZone>()
                .Include(a => a.StorageLocationAccessZones);                
        }
    }
}
