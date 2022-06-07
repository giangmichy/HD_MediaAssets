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
    //[Service(ServiceType = typeof(IProgrammeRepository))]
    public class ProgrammeStore : StoreBase<Programme,Guid>, IProgrammeStore {
        ContentsDbContext _dbContext;
        public ProgrammeStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
            _dbContext = context;
        }

        public async override Task<Programme> GetByIdAsync(Guid id) {
            return await Query().Where(a => a.Id == id).FirstOrDefaultAsync();

        }
        public override IQueryable<Programme> Query() {
            return base.Query()
                .Include(c=>c.ProgrammeGroup)
                .Include(c=>c.ProgrammeGenres).ThenInclude(c=>c.Genre)
                ;
        }

        //public IQueryable<Programme> QueryBySyncField(string fieldName, SyncStatus syncStatus)
        //{
        //    var propertyExist = typeof(Programme).GetProperty(fieldName) != null;
        //    if (propertyExist)
        //    {
        //        var conn = ConnectionFactory.CreateReadOnlyDbConnection();
        //        var query = conn.Query<Programme>($"select * from {_dbContext.AssetSchema}.{nameof(Programme)} where {fieldName}=@syncStatus", new { syncStatus });
        //        return query.AsQueryable();
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        public async Task UpdateRangeAsync(IEnumerable<Programme> data)
        {
            DbContext.UpdateRange(data);
            await DbContext.SaveChangesAsync(CancellationToken);

        }
    }
}
