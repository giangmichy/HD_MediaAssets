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
    [Service(ServiceType = typeof(IContentMetadataProfileRepository))]
    public class ContentMetadataProfileRepository : Repository<ContentMetadataProfile>, IContentMetadataProfileRepository
    {
        public ContentMetadataProfileRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentMetadataProfile> Get(Guid id)
        {
            return _context.Query<ContentMetadataProfile>()
                .Where(a => a.Id == id)
                .Include(a => a.ContentMetadataFieldsets);                              
        }
        public override IQueryable<ContentMetadataProfile> List()
        {
            return _context.Query<ContentMetadataProfile>()
                .Include(a => a.ContentMetadataFieldsets);
        }
    }
}
