using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using Microsoft.Extensions.Configuration;

namespace HD.Station.Contents.Manager.Managers
{
    public class HistoryManager : ManagerBase<AssetDownload,Guid>
    {
        private IHistoryDownloadStore HistoryDownloadStore { get; set; }
        private IAssetStore AssetStore { get; set; }
        private IContentStore ContentStore { get; set; }
        public HistoryManager(IServiceProvider serviceProvider, IHistoryDownloadStore historyDownloadStore, IContentStore contentStore, IAssetStore assetStore) : base(serviceProvider, historyDownloadStore)
        {
            HistoryDownloadStore = historyDownloadStore;
            ContentStore = contentStore;
            AssetStore = assetStore;
        }

        public async Task<List<(Asset asset, AssetDownload history)>> GetDownloadHistoryOfContentAsync(Guid id)
        {
            var assets = AssetStore.Query()
                .Where(a => a.ContentId == id)
                .Where(a => (a.Status ==MediaStatus.Online && a.ReferenceType == null) || a.ReferenceType != ReferenceType.UploadPart).ToList();
            var histories = from h in HistoryDownloadStore.Query().Where(d => d.Status == DownloadStatus.Completed)
                            join a in assets on h.AssetId equals a.Id into temp
                            from t in temp
                            select new {Asset = t, DownloadHistory = h };
            //var downloadHistory = HistoryDownloadStore.Query()
            //    .Join(assets, h => h.AssetId, a => a.Id, (h, a) => new { Asset = a, DownloadHistory = h })
            //    .ToList();
            var result = new List<(Asset, AssetDownload)>();
            foreach (var history in histories)
            {
                var item = (history.Asset, history.DownloadHistory);
                result.Add(item);
            }
            return result;
        }
        
    }

    //public class AssetAudit
    //{
    //    public Guid AuditId { get; set; }
    //    public DateTimeOffset DateTime { get; set; }
    //    public string App { get; set; }
    //    public string State { get; set; }
    //    public object Entity { get; set; }
    //    public string User { get; set; }
    //    public string Database { get; set; }
    //    public string Schema { get; set; }
    //    public string Table { get; set; }
    //    public Dictionary<string, object> KeyValues { get; set; }
    //    public Dictionary<string, object> OriginalValues { get; set; }
    //    public Dictionary<string, object> CurrentValues { get; set; }
    //}
}
