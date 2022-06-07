using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;

namespace HD.Station.Contents {
    public interface IChannelManager {
        Task<IQueryable<Channel>> GetAllAsync();
        Task<(OperationResult State, Channel Value)> GetAsync(Guid producerId);
        Task<(OperationResult State, Channel Value)> CreateAsync(Channel producer);
        Task<OperationResult> DeleteAsync(Guid id);
        Task<OperationResult> UpdateAsync(Channel producer);
        List<Channel> GetAvailableChannelAsync(bool isDisable = false);

    }
}
