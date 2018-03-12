using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MAM.ApplicationCore.Entities.MediaAsset;
using HD.MAM.Infrastructure.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MAM.ApplicationCore.Repositories;
using HD.Station;

namespace HD.MAM.Infrastructure.Repositories
{
    [Service(ServiceType = typeof(IMediaAssetRepository))]
    public class MediaAssetRepository : Repository<MediaAsset>, IMediaAssetRepository
    {
        public MediaAssetRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<MediaAsset> Get(Guid id)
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
