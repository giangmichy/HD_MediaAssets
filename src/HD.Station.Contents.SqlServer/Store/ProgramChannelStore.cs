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
    [Service(ServiceType = typeof(IProgramChannelStore))]
    public class ProgramChannelStore : StoreBase<ProgrammeChannel, Guid>, IProgramChannelStore {
        public ProgramChannelStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }
        public override IQueryable<ProgrammeChannel> Query() {
            return base.Query().Include(a => a.Programme).Include(a => a.Channel);
        }
        public async override Task<ProgrammeChannel> GetByIdAsync(Guid id) {
            return await Query().Include(a => a.Programme).Include(a => a.Channel).Where(a => a.Id == id).FirstOrDefaultAsync();

        }

        public async Task SetChannelsAsync(Guid programmeId, IEnumerable<ProgrammeChannel> programmeChannels)
        {
            var existing = DbContext.Set<ProgrammeChannel>().Where(p => p.ProgrammeId == programmeId);
            if (!programmeChannels.Any())
            {
                DbContext.RemoveRange(existing);
            }
            else
            {
                var newChannelIds = programmeChannels.Select(p => p.ChannelId).ToArray();
                var removed = existing.Where(p => !newChannelIds.Contains(p.ChannelId));

                if (removed.Any())
                {
                    DbContext.RemoveRange(removed);
                }
                var oldChannelIds = await existing.Where(p => p.ProgrammeId == programmeId).Select(p => p.ChannelId).ToArrayAsync(CancellationToken);

                var addNew = programmeChannels.Where(p => !oldChannelIds.Contains(p.ChannelId));

                DbContext.AddRange(addNew);
            }

            await DbContext.SaveChangesAsync(CancellationToken);
        }
    }
}
