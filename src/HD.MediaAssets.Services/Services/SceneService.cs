using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;


namespace HD.MediaAssets.Web.Services
{
    [Service(ServiceType = typeof(ISceneService))]
	public class SceneService : Service<Scene, ISceneRepository>, ISceneService
    {
		public SceneService(ISceneRepository repository) : base(repository)
		{
		}
	}    
}
