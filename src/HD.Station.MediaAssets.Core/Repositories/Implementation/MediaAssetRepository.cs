using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.MediaAssets.Entities;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station.MediaAssets.Repositories;
using HD.Station;
using HD.Station.MediaAssets.Core.Services;
using HD.Station.MediaAssets.Core.Context;

namespace HD.Station.MediaAssets.Repositories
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
