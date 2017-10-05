using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using HD.MediaAssets.ApplicationCore.Repositories;
using Microsoft.EntityFrameworkCore;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    [Service(ServiceType = typeof(ITemplateItemRepository))]
    public class TemplateItemRepository : Repository<TemplateItem>, ITemplateItemRepository
    {
        public TemplateItemRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<TemplateItem> Get(Guid id)
        {
            return _context.Query<TemplateItem>()
                .Where(a => a.Id == id)
                .Include(a => a.TemplateItemAssetTypeRequests)
                ;
        }

        public override IQueryable<TemplateItem> List()
        {
            return _context.Query<TemplateItem>()
                .Include(a => a.TemplateItemAssetTypeRequests)
                ;

        }

    }
}
