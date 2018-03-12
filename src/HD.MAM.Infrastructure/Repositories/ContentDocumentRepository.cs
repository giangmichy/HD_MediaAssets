using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.TVAD.ApplicationCore.Entities;
using HD.TVAD.Infrastructure.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.TVAD.ApplicationCore.Repositories;
using HD.Station;

namespace HD.TVAD.Infrastructure.Repositories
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
                .Include(a => a.Type)
                .Include(a => a.Content)
                .Include(a => a.Asset);
        }
        public override IQueryable<ContentDocument> List()
        {
            return _context.Query<ContentDocument>()
                .Include(a => a.Type)
                .Include(a => a.Content)
                .Include(a => a.Asset);
        }
    }
}
