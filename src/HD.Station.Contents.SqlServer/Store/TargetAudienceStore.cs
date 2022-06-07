using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Stores {
    //[Service(ServiceType = typeof(ITargetAudienceRepository))]
    public class TargetAudienceStore : StoreBase<TargetAudience,Guid>, ITargetAudienceStore {
        public TargetAudienceStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }

        public async override Task<TargetAudience> GetByIdAsync(Guid id) {
            return await Query().Where(a => a.Id == id).FirstOrDefaultAsync();

        }
        public override IQueryable<TargetAudience> Query() {
            return base.Query();
        }
    }
}
