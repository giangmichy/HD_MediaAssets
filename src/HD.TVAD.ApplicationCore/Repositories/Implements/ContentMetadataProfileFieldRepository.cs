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
    [Service(ServiceType = typeof(IContentMetadataProfileFieldRepository))]
    public class ContentMetadataProfileFieldRepository : Repository<ContentMetadataProfileField>, IContentMetadataProfileFieldRepository
    {
        public ContentMetadataProfileFieldRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentMetadataProfileField> Get(Guid id)
        {
            return _context.Query<ContentMetadataProfileField>()
                .Where(a => a.Id == id)
                .Include(a => a.ContentMetadataFieldset)
                .Include(a => a.ContentMetadataInfo);
                                
        }
        public override IQueryable<ContentMetadataProfileField> List()
        {
            return _context.Query<ContentMetadataProfileField>()
                .Include(a => a.ContentMetadataFieldset)
                .Include(a => a.ContentMetadataInfo);
        }
    }
}
