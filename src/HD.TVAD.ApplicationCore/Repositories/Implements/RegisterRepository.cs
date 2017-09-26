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
