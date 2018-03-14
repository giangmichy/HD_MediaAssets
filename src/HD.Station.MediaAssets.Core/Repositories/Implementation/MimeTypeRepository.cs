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
    [Service(ServiceType = typeof(IMimeTypeRepository))]
    public class MimeTypeRepository : Repository<MimeType>, IMimeTypeRepository
    {
        public MimeTypeRepository(IDataContext context) : base(context)
        {
        }

        public IQueryable<MimeType> Get(string id)
        {
            return _context.Query<MimeType>()
                .Where(a => a.InternetMediaType == id)
                .Include(a => a.Assets).Include(a => a.AssetLocators);



        }
        public override IQueryable<MimeType> List()
        {
            return _context.Query<MimeType>()
                .Include(a => a.Assets).Include(a => a.AssetLocators);
        }
    }
}
