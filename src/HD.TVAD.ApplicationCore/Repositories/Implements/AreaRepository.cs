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
    [Service(ServiceType = typeof(IAreaRepository))]
    public class AreaRepository : Repository<Areas>, IAreaRepository
    {
        public AreaRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<Areas> Get(Guid id)
        {
            return _context.Query<Areas>()
                .Where(a => a.Id == id);

        }
        public override IQueryable<Areas> List()
        {
            return _context.Query<Areas>();
        }
    }    
}
