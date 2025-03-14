using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Stores {
    //[Service(ServiceType = typeof(IChannelStore))]
    public class ChannelStore : StoreBase<Channel, Guid>, IChannelStore {

        ContentsDbContext _dbContext;
        public ChannelStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
            _dbContext = context;
        }

        public async override Task<Channel> GetByIdAsync(Guid id) {
            return await Query().Include(a => a.Agency).Where(a => a.Id == id).FirstOrDefaultAsync();
        }

        public override IQueryable<Channel> Query() {
            return base.Query().Include(a => a.Agency);
        }

        //public IQueryable<Channel> QueryBySyncField(string fieldName, SyncStatus syncStatus)
        //{
        //    var propertyExist = typeof(Channel).GetProperty(fieldName) != null;
        //    if (propertyExist)
        //    {
        //        var conn = ConnectionFactory.CreateReadOnlyDbConnection();
        //        var query = conn.Query<Channel>($"select * from {_dbContext.AssetSchema}.{nameof(Channel)} where {fieldName}=@syncStatus", new { syncStatus });
        //        return query.AsQueryable();
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        public async Task UpdateRangeAsync(IEnumerable<Channel> channels)
        {
            DbContext.UpdateRange(channels);
            await DbContext.SaveChangesAsync(CancellationToken);

        }
    }
}
