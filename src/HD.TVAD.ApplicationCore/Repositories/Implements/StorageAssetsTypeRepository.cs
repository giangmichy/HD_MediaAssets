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
    [Service(ServiceType = typeof(IAssetsTypeRepository))]
    public class AssetsTypeRepository : Repository<AssetType>, IAssetsTypeRepository
    {
        public AssetsTypeRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<AssetType> Get(Guid id)
        {
            return _context.Query<AssetType>()
                .Where(a => a.Id == id)
                .Include(a => a.StorageLocations);               

        }
        public override IQueryable<AssetType> List()
        {
            return _context.Query<AssetType>()
                .Include(a => a.StorageLocations);                
        }
    }
}
