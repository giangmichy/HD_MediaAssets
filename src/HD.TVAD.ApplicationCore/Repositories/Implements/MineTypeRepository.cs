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
    [Service(ServiceType = typeof(IMineTypeRepository))]
    public class MineTypeRepository : Repository<MineType>, IMineTypeRepository
    {
        public MineTypeRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<MineType> GetByName(string name)
        {
            return _context.Query<MineType>()
                .Where(a => a.InternetMediaType == name)
                .Include(a => a.AssetLocators).Include(a => a.Assets);               

        }
        public override IQueryable<MineType> List()
        {
            return _context.Query<MineType>()
                .Include(a => a.AssetLocators).Include(a => a.Assets);                
        }
    }
}
