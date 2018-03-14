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
    [Service(ServiceType = typeof(IProducerRepository))]
    public class ProducerRepository : Repository<Producer>, IProducerRepository
    {
        public ProducerRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<Producer> Get(Guid id)
        {
            return _context.Query<Producer>()
                .Where(a => a.Id == id);

        }
        public override IQueryable<Producer> List()
        {
            return _context.Query<Producer>();
        }
    }
}
