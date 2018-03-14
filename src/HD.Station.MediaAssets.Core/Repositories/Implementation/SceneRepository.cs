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
    [Service(ServiceType = typeof(ISceneRepository))]
    public class SceneRepository : Repository<Scene>, ISceneRepository
    {
        public SceneRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<Scene> Get(Guid id)
        {
            return _context.Query<Scene>()
                .Where(a => a.Id == id);            
                
        }
        public override IQueryable<Scene> List()
        {
            return _context.Query<Scene>();
                
                
        }
    }
}
