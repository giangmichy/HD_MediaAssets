using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Linq;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.Security;

namespace HD.Station.Contents.SqlServer.Stores
{
    public class ContentLogStore : StoreBase<ContentLog,Guid>, IContentLogStore
    {
        public ContentLogStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider)
        {

        }

        public override Task<(OperationResult State, ContentLog Value)> AddAsync(ContentLog entity)
        {
            entity.CreatedDate = DateTimeOffset.Now;
            entity.User = entity.User ?? HttpContext.User?.GetName() ?? "";
            return base.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<ContentLog> logs)
        {
            var data = logs.Select(l =>
            {
                l.CreatedDate = l.CreatedDate ?? DateTimeOffset.Now;
                l.User = l.User ?? (HttpContext.User?.GetName() ?? "");
                return l;
            }).ToArray();

            await DbContext.AddRangeAsync(data);
            await DbContext.SaveChangesAsync();
        }


    }
}
