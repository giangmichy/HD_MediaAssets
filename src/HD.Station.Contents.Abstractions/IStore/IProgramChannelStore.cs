using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Stores {
    public interface IProgramChannelStore : IStore<ProgrammeChannel, Guid> {
        Task SetChannelsAsync(Guid programmeId, IEnumerable<ProgrammeChannel> programmeChannels);
    }
}
