using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using HD.MediaAssets.ApplicationCore.Repositories;
using HD.Station;


namespace HD.MediaAssets.Web.Services
{
    [Service(ServiceType = typeof(IAssetService))]
    public class AssetService : Service<Asset, IAssetRepository>, IAssetService
    {
        public AssetService(IAssetRepository repository) : base(repository)
        {
        }
    }
}
