using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.Security;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Stores {
    public class ContentDeletedStore : StoreBase<ContentDeleted, Guid>, IContentDeletedStore {

        ContentsDbContext _dbContext;
        public ContentDeletedStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
            _dbContext = context;
        }

        public override Task<(OperationResult State, ContentDeleted Value)> AddAsync(ContentDeleted entity)
        {
            //entity.User = HttpContext.User.GetName();
            return base.AddAsync(entity);
        }
        public override Task<OperationResult> UpdateAsync(ContentDeleted entity)
        {
            entity.LastModified = DateTimeOffset.Now;
            return base.UpdateAsync(entity);
        }
    }
}
