using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;

namespace HD.MediaAssets.Web.Services
{
    [Service(ServiceType = typeof(IMediaAssetService))]
	public class MediaAssetService : Service<MediaAsset, IMediaAssetRepository>, IMediaAssetService
    {
		public MediaAssetService(IMediaAssetRepository repository) : base(repository)
		{
		}        
    }    
}
