using System;
using System.Collections.Generic;
using System.Text;
using HD.Data;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Stores {
    public interface IContentChannelStore : IStore<ContentChannel, Guid> {
        Task SetContentChannelsAsync(Guid contentId, params Guid[] guids);
    }
}
