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
    [Service(ServiceType = typeof(IRegisterRepository))]
    public class RegisterRepository : Repository<Register>, IRegisterRepository
    {
        public RegisterRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<Register> Get(Guid id)
        {
            return _context.Query<Register>()
                .Where(a => a.Id == id);

        }
        public override IQueryable<Register> List()
        {
            return _context.Query<Register>();
        }
    }
}
