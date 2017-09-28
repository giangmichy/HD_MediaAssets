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
    [Service(ServiceType = typeof(IContentMetadataRepository))]
    public class ContentMetadataRepository : Repository<ContentMetadata>, IContentMetadataRepository
    {
        public ContentMetadataRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentMetadata> Get(Guid id)
        {
            return _context.Query<ContentMetadata>()
                .Where(a => a.Id == id)                
                .Include(a => a.ContentMetadataValue)
                .Include(a => a.ContentMetadataInfo);                
        }
        public override IQueryable<ContentMetadata> List()
        {
            return _context.Query<ContentMetadata>()
                .Include(a => a.ContentMetadataValue)
                .Include(a => a.ContentMetadataInfo);
        }
    }
}
