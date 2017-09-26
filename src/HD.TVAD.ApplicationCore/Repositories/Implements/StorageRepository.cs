using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.MediaAssets.ApplicationCore.Entities.Storage;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    [Service(ServiceType = typeof(IStorageRepository))]
    public class StorageRepository : Repository<Storage>, IStorageRepository
    {
        public StorageRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<Storage> GetByName(string name)
        {
            return _context.Query<Storage>()
                .Where(a => a.Name == name)
                .Include(a => a.Locations);               

        }
        public override IQueryable<Storage> List()
        {
            return _context.Query<Storage>()
                .Include(a => a.Locations);                
        }
    }
}
