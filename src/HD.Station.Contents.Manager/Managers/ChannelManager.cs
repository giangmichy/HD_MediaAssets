using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;

namespace HD.Station.Contents.Manager {
    public class ChannelManager : ManagerBase<Channel, Guid>, IChannelManager {

        IChannelStore _store;
        public ChannelManager(IServiceProvider serviceProvider, IChannelStore channelStore) : base(serviceProvider, channelStore) {
            _store = channelStore;
        }

        public async Task<IQueryable<Channel>> GetAllAsync() {
            return await base.QueryAsync();
        }
        public async Task<(OperationResult State, Channel Value)> GetAsync(Guid id) {
            return await base.GetByIdAsync(id);
        }
        public async Task<(OperationResult State, Channel Value)> CreateAsync(Channel channel) {
            return await base.AddAsync(channel);
        }
        public override async Task<OperationResult> UpdateAsync(Channel producer) {
            return await base.UpdateAsync(producer);
        }
        public async Task<OperationResult> DeleteAsync(Guid id) {
            return await base.DeleteByIdAsync(id);
        }
        public List<Channel> GetAvailableChannelAsync(bool isDisable = false) {
            return Store.Query().Where(channel => channel.Disabled == isDisable).ToList();

        }
        
    }
}
