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
    [Service(ServiceType = typeof(IContentMetadataValueRepository))]
    public class ContentMetadataValueRepository : Repository<ContentMetadataValue>, IContentMetadataValueRepository
    {
        public ContentMetadataValueRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentMetadataValue> Get(Guid id)
        {
            return _context.Query<ContentMetadataValue>()
                .Where(a => a.Id == id)
                .Include(a => a.ContentMetadataInfo)
                .Include(a => a.ContentMetadatas)
                .Include(a => a.GroupParentContentMetadataVal);
                               
        }
        public override IQueryable<ContentMetadataValue> List()
        {
            return _context.Query<ContentMetadataValue>()
                .Include(a => a.ContentMetadataInfo)
                .Include(a => a.ContentMetadatas)
                .Include(a => a.GroupParentContentMetadataVal);
        }
    }
}
