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
    [Service(ServiceType = typeof(IFileRepository))]
    public class FileRepository : Repository<File>, IFileRepository
    {
        public FileRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<File> Get(Guid id)
        {
            return _context.Query<File>()
                .Where(a => a.Id == id).Include(a => a.FileContents);

        }
        public override IQueryable<File> List()
        {
            return _context.Query<File>().Include(a => a.FileContents);

        }
    }
}
