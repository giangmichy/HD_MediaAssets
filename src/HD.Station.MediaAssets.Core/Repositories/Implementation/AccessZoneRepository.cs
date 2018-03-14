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
    [Service(ServiceType = typeof(IAccessZoneRepository))]
    public class AccessZoneRepository : Repository<AccessZone>, IAccessZoneRepository
    {
        public AccessZoneRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<AccessZone> Get(Guid id)
        {
            return _context.Query<AccessZone>()
                .Where(a => a.Id == id)
                .Include(a => a.StorageLocationAccessZones);               

        }
        public override IQueryable<AccessZone> List()
        {
            return _context.Query<AccessZone>()
                .Include(a => a.StorageLocationAccessZones);                
        }
    }
}
