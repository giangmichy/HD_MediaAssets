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
    [Service(ServiceType = typeof(IAgencyStore))]
    public class AgencyStore : StoreBase<Agency, Guid>, IAgencyStore
    {
        public AgencyStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }

    }
}
