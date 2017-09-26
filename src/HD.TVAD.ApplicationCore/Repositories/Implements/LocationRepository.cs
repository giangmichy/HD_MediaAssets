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
    [Service(ServiceType = typeof(ILocationRepository))]
    public class LocationRepository : Repository<Location>, ILocationRepository
    {
        public LocationRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<Location> Get(Guid id)
        {
            return _context.Query<Location>()
                .Where(a => a.Id == id)
                .Include(a => a.LocationAccessZones);
                
                

        }
        public override IQueryable<Location> List()
        {
            return _context.Query<Location>()
                .Include(a => a.LocationAccessZones);                
        }
    }    
}
