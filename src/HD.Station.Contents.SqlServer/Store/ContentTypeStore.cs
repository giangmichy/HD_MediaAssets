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
    //[Service(ServiceType = typeof(IContentTypeStore))]
    public class ContentTypeStore : StoreBase<ContentType,Guid>, IContentTypeStore {
        public ContentTypeStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }

        public async override Task<ContentType> GetByIdAsync(Guid id) {
            return await Query().Where(a => a.Id == id).FirstOrDefaultAsync();

        }
        public override IQueryable<ContentType> Query() {
            return base.Query();
        }
    }
}
