using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Store
{
    public class ContentApprovalStateStore : StoreBase<ContentApprovalState, Guid>, IContentApprovalStateStore
    {
        public ContentApprovalStateStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider)
        {
        }
    }
}
