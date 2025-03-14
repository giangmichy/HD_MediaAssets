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
    [Service(ServiceType = typeof(IAccountInfoStore))]
    public class AccountInfoStore : StoreBase<AccountInfo, Guid>, IAccountInfoStore
    {
        public AccountInfoStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }

    }
}
