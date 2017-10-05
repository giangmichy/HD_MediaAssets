using System;
using System.Linq;
using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using HD.MediaAssets.ApplicationCore.Data;
using Microsoft.EntityFrameworkCore;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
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
                .Where(a => a.Id == id)
                .Include(a => a.Asset)
                .Include(a => a.SceneComments);
        }
        public override IQueryable<Scene> List()
        {
            return _context.Query<Scene>()
                .Include(a => a.Asset)
                .Include(a => a.SceneComments);

        }
    }
}
