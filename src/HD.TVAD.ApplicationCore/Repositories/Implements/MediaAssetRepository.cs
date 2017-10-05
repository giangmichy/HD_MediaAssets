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
    [Service(ServiceType = typeof(IMediaAssetRepository))]
    public class MediaAssetRepository : Repository<MediaAsset>, IMediaAssetRepository
    {
        public MediaAssetRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<MediaAsset> GetByName(Guid id)
        {
            return _context.Query<MediaAsset>()
                .Where(a => a.Id == id)
                .Include(a => a.Assets);               

        }
        public override IQueryable<MediaAsset> List()
        {
            return _context.Query<MediaAsset>()
                .Include(a => a.Assets);                
        }
    }
}
