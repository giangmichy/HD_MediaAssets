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
    [Service(ServiceType = typeof(IStorageLocationAccessTypeRepository))]
    public class StorageLocationAccessTypeRepository : Repository<StorageLocationAccessType>, IStorageLocationAccessTypeRepository
    {
        public StorageLocationAccessTypeRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<StorageLocationAccessType> Get(Guid id)
        {
            return _context.Query<StorageLocationAccessType>()
                .Where(a => a.Id == id)
                .Include(a => a.StorageLocationAccesses);               

        }
        public override IQueryable<StorageLocationAccessType> List()
        {
            return _context.Query<StorageLocationAccessType>()
                .Include(a => a.StorageLocationAccesses);
        }
    }
}
