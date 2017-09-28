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
    [Service(ServiceType = typeof(IContentMetadataFieldsetRepository))]
    public class ContentMetadataFieldsetRepository : Repository<ContentMetadataFieldset>, IContentMetadataFieldsetRepository
    {
        public ContentMetadataFieldsetRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentMetadataFieldset> Get(Guid id)
        {
            return _context.Query<ContentMetadataFieldset>()
                .Where(a => a.Id == id)
                .Include(a => a.ContentMetadataProfileFields)
                .Include(a => a.ContentMetadataProfile);                               
        }
        public override IQueryable<ContentMetadataFieldset> List()
        {
            return _context.Query<ContentMetadataFieldset>()
                .Include(a => a.ContentMetadataProfileFields)
                .Include(a => a.ContentMetadataProfile);
        }
    }
}
