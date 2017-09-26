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
    [Service(ServiceType = typeof(IFileDetailRepository))]
    public class FileDetailRepository : Repository<FileDetail>, IFileDetailRepository
    {
        public FileDetailRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<FileDetail> Get(Guid id)
        {
            return _context.Query<FileDetail>()
                .Where(a => a.Id == id);

        }
        public override IQueryable<FileDetail> List()
        {
            return _context.Query<FileDetail>();
                
        }
    }    
}
