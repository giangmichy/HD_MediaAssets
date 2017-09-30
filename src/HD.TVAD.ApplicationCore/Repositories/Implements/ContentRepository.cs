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
    [Service(ServiceType = typeof(IContentRepository))]
    public class ContentRepository : Repository<Content>, IContentRepository
    {
        public ContentRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<Content> Get(Guid id)
        {
            return _context.Query<Content>()
                .Where(a => a.Id == id)
                .Include(a => a.Type)
                .Include(a => a.Area)
                .Include(a => a.Producer)
                .Include(a => a.ProductGroup)
                .Include(a => a.Register)
                .Include(a => a.SpotAssetByAssets)
                .Include(a => a.AnnexContractAssets)
                .Include(a => a.Versions);
        }
        public override IQueryable<Content> List()
        {
            return _context.Query<Content>()
                .Include(a => a.Type)
                .Include(a => a.Area)
                .Include(a => a.Producer)
                .Include(a => a.ProductGroup)
                .Include(a => a.Register)
                .Include(a => a.Versions);
        }
    }
}
