using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;


namespace HD.MediaAssets.Web.Services
{
    [Service(ServiceType = typeof(ISceneCommentService))]
	public class SceneCommentService : Service<SceneComment, ISceneCommentRepository>, ISceneCommentService
    {
		public SceneCommentService(ISceneCommentRepository repository) : base(repository)
		{
		}
	}    
}
