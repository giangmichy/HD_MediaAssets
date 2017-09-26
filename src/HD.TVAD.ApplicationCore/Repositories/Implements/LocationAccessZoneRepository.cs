using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    [Service(ServiceType = typeof(ILocationAccessZoneRepository))]
    public class LocationAccessZoneRepository : Repository<LocationAccessZone>, ILocationAccessZoneRepository
    {
        public LocationAccessZoneRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<LocationAccessZone> Get(Guid id)
        {
            return _context.Query<LocationAccessZone>()
                .Where(a => a.Id == id)
                .Include(a => a.LocationAccessZoneUri);
                
                

        }
        public override IQueryable<LocationAccessZone> List()
        {
            return _context.Query<LocationAccessZone>()
                .Include(a => a.LocationAccessZoneUri);                
        }
    }    
}
