using System;
using System.Linq;
using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using HD.MediaAssets.ApplicationCore.Data;
using Microsoft.EntityFrameworkCore;
using HD.Station;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    [Service(ServiceType = typeof(ISceneCommentRepository))]
    public class SceneCommentRepository : Repository<SceneComment>, ISceneCommentRepository
    {
        public SceneCommentRepository(IDataContext context) : base(context)
        {
        }

        public override IQueryable<SceneComment> Get(Guid id)
        {
            return _context.Query<SceneComment>()
                .Where(a => a.Id == id)
                .Include(a => a.Scene);
                
        }
        public override IQueryable<SceneComment> List()
        {
            return _context.Query<SceneComment>()
                .Include(a => a.Scene);                

        }
    }
}
