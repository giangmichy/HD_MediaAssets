using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MAM.ApplicationCore.Entities;
using HD.MAM.Infrastructure.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MAM.ApplicationCore.Repositories;
using HD.Station;

namespace HD.MAM.Infrastructure.Repositories
{
    [Service(ServiceType = typeof(IFileDetailRepository))]
    public class FileDetailRepository : Repository<FileDetail>, IFileDetailRepository
    {
        public FileDetailRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<FileDetail> Get(Guid id)
        {
            return _context.Query<FileDetail>()
                .Where(a => a.Id == id).Include(a=>a.FileDetailLocations);

        }
        public override IQueryable<FileDetail> List()
        {
            return _context.Query<FileDetail>().Include(a => a.FileDetailLocations);
                
        }
    }    
}
