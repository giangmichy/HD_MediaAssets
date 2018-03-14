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
    [Service(ServiceType = typeof(IStorageRepository))]
    public class StorageRepository : Repository<Storage>, IStorageRepository
    {
        public StorageRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<Storage> Get(Guid id)
        {
            return _context.Query<Storage>()
                .Where(a => a.Id == id)
                .Include(a => a.StorageLocations);               

        }
        public override IQueryable<Storage> List()
        {
            return _context.Query<Storage>()
                .Include(a => a.StorageLocations);                
        }
    }
}
