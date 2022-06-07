using HD.Data;
using HD.Station.Contents.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Censorship
{
    public class ApprovalTypeStore : StoreBase<ApprovalType, Guid>, IApprovalTypeStore
    {
        public ApprovalTypeStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider)
        {
        }
    }
}
