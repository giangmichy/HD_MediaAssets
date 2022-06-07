using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.Manager {
    public class TargetAudienceManager : ManagerBase<TargetAudience, Guid>, ITargetAudienceManager {

        public TargetAudienceManager(IServiceProvider serviceProvider, ITargetAudienceStore contentRepository) : base(serviceProvider, contentRepository) {
        }

        public async Task<IQueryable<TargetAudience>> GetAllAsync() {
            return await base.QueryAsync();
        }
        public async Task<(OperationResult State, TargetAudience Value)> GetAsync(Guid id) {
            return await base.GetByIdAsync(id);
        }
        public async Task<(OperationResult State, TargetAudience Value)> CreateAsync(TargetAudience targetAudience) {
            return await base.AddAsync(targetAudience);
        }
        public override async Task<OperationResult> UpdateAsync(TargetAudience producer) {
            return await base.UpdateAsync(producer);
        }
        public async Task<OperationResult> DeleteAsync(Guid id) {
            return await base.DeleteByIdAsync(id);
        }
    }
}
