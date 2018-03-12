using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MAM.Infrastructure.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MAM.ApplicationCore.Repositories;
using HD.MAM.ApplicationCore.Entities.MediaAsset;
using HD.Station;

namespace HD.MAM.Infrastructure.Repositories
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
