using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Integration;

namespace HD.Station.Contents.Manager.Factories
{
    public class ContentsFactory : IContentsFactory
    {
        private IContentStore _contentStore;
        private IProgrammeStore _programmeStore;
        private IAssetStore _assetStore;
        public ContentsFactory(IProgrammeStore programmeStore, IContentStore contentStore, IAssetStore assetStore)
        {
            _programmeStore = programmeStore;
            _contentStore = contentStore;
            _assetStore = assetStore;
        }
        public async Task<DateTimeOffset?> GetBroadcastDateByAssetIdAsync(Guid assetId)
        {
            try
            {
                var asset = await _assetStore.GetByIdAsync(assetId);
                if (asset != null)
                {
                    var content = await _contentStore.GetByIdAsync(asset.ContentId ?? Guid.Empty);
                    if (content != null)
                    {
                        return content.BroadcastDate;
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<DateTimeOffset?> GetBroadcastDateByContentIdAsync(Guid contentId)
        {
            try
            {

                var content = await _contentStore.GetByIdAsync(contentId);
                if (content != null)
                {
                    return content.BroadcastDate;
                }

                return null;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public async Task<Dictionary<Guid, string>> GetProgrammeAsync()
        {
            try
            {
                var programmes = _programmeStore.Query().ToDictionary(a => a.Id, a => a.Name);
                return programmes;
            }
            catch (Exception ex)
            {
                return new Dictionary<Guid, string>();
            }
        }

    }
}
