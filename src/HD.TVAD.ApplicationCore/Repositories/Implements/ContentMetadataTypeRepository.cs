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
    [Service(ServiceType = typeof(IContentMetadataTypeRepository))]
    public class ContentMetadataTypeRepository : Repository<ContentMetadataType>, IContentMetadataTypeRepository
    {
        public ContentMetadataTypeRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentMetadataType> Get(Guid id)
        {
            return _context.Query<ContentMetadataType>()
                .Where(a => a.Id == id)              
                .Include(a => a.ContentMetadataInfos);                
        }
        public override IQueryable<ContentMetadataType> List()
        {
            return _context.Query<ContentMetadataType>()
                .Include(a => a.ContentMetadataInfos);
        }
    }
}
