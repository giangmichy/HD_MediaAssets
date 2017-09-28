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
    [Service(ServiceType = typeof(IContentMetadataInfoRepository))]
    public class ContentMetadataInfoRepository : Repository<ContentMetadataInfo>, IContentMetadataInfoRepository
    {
        public ContentMetadataInfoRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentMetadataInfo> Get(Guid id)
        {
            return _context.Query<ContentMetadataInfo>()
                .Where(a => a.Id == id)
                .Include(a => a.ContentMetadataProfileFields)
                .Include(a => a.ContentMetadatas)
                .Include(a => a.ContentMetadataValues)
                .Include(a => a.ContentMetadataType);                
        }
        public override IQueryable<ContentMetadataInfo> List()
        {
            return _context.Query<ContentMetadataInfo>()
                .Include(a => a.ContentMetadataProfileFields)
                .Include(a => a.ContentMetadatas)
                .Include(a => a.ContentMetadataValues)
                .Include(a => a.ContentMetadataType);
        }
    }
}
