using HD.Data;
using HD.Station.Contents.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Censorship
{
    public class ApprovalLevelStore : StoreBase<ApprovalLevel, Guid>, IApprovalLevelStore
    {
        public ApprovalLevelStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider)
        {
        }
    }
}
