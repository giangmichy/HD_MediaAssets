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

    [Service(ServiceType = typeof(IContentTypeRepository))]
    public class ContentTypeRepository : Repository<ContentType>, IContentTypeRepository
    {
        public ContentTypeRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentType> Get(Guid id)
        {
            return _context.Query<ContentType>();               

        }
        public override IQueryable<ContentType> List()
        {
            return _context.Query<ContentType>().OrderBy(a => a.Index);
        }
    }
}
