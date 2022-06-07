using System;
using System.Collections.Generic;
using System.Text;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.SqlServer.Stores
{
    public class ContentRunLogsStore: StoreBase<ContentRunLogs,Guid>, IContentRunLogsStore
    {
        public ContentRunLogsStore(ContentsDbContext dbContext, IServiceProvider serviceProvider): base(dbContext, serviceProvider)
        {

        }
    }
}
