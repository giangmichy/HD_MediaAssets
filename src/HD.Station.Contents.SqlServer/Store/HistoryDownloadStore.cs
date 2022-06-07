using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets.Data;

namespace HD.Station.Contents.SqlServer.Store
{
    public class HistoryDownloadStore  : StoreBase<AssetDownload, Guid>, IHistoryDownloadStore
    {
        private ContentsDbContext DbContext { get; set; }

        public HistoryDownloadStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider)
        {
            DbContext = context;
        }

        public async Task<AssetDownload> GetByIdAsync(Guid id)
        {
            return await base.GetByIdAsync(id);
        }

        public IQueryable<AssetDownload> GetByAssetId(Guid id)
        {
            return Query().Where(d => d.AssetId == id);
        }
    }
}
