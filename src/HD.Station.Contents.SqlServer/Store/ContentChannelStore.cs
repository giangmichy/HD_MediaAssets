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
    [Service(ServiceType = typeof(IContentChannelStore))]
    public class ContentChannelStore : StoreBase<ContentChannel, Guid>, IContentChannelStore
    {
        public ContentChannelStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }
        public async Task SetContentChannelsAsync(Guid contentId, params Guid[] guids)
        {
            using (var trans = DbContext.Database.BeginTransaction())
            {
                var deleteSubjects = DbContext.Set<ContentChannel>().Where(s => s.ContentId == contentId && !guids.Contains(s.ChannelId));
                DbContext.RemoveRange(deleteSubjects);
                var insertSubjects = DbContext.Set<Channel>().Where(s => guids.Contains(s.Id)
                    && !DbContext.Set<ContentChannel>().Where(cs => cs.ContentId == contentId).Select(cs => cs.ChannelId).Contains(s.Id))
                    .Select(s => new ContentChannel { ContentId = contentId, ChannelId = s.Id });
                DbContext.AddRange(insertSubjects);
                await DbContext.SaveChangesAsync();
                trans.Commit();
            }
        }
    }
}
