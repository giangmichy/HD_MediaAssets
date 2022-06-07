using System;
using System.Collections.Generic;
using System.Text;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.SqlServer.Stores
{
    public class ContentOrganizationalUnitStore : StoreBase<ContentOrganizationalUnit, Guid>, IContentOrganizationalUnitStore {
        public ContentOrganizationalUnitStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider) {
        }
    }
}
