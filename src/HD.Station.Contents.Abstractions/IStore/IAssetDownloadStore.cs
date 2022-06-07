using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.MediaAssets.Data;

namespace HD.Station.Contents.Stores
{
    public interface IHistoryDownloadStore : IStore<AssetDownload,Guid>
    {
        Task<AssetDownload> GetByIdAsync(Guid id);
        IQueryable<AssetDownload> GetByAssetId(Guid id);
    }
}
