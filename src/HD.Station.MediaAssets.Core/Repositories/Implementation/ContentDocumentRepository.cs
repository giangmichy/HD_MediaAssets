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
    [Service(ServiceType = typeof(IContentDocumentRepository))]
    public class ContentDocumentRepository : Repository<ContentDocument>, IContentDocumentRepository
    {
        public ContentDocumentRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<ContentDocument> Get(Guid id)
        {
            return _context.Query<ContentDocument>()
                .Where(a => a.Id == id)
                .Include(a => a.Content)
                .Include(a => a.Asset);
        }
        public override IQueryable<ContentDocument> List()
        {
            return _context.Query<ContentDocument>()
                .Include(a => a.Content)
                .Include(a => a.Asset);
        }
    }
}
