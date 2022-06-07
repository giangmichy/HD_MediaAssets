using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;

namespace HD.Station.Contents {
    public interface ITargetAudienceManager {
        Task<IQueryable<TargetAudience>> GetAllAsync();
        Task<(OperationResult State, TargetAudience Value)> GetAsync(Guid producerId);
        Task<(OperationResult State, TargetAudience Value)> CreateAsync(TargetAudience producer);
        Task<OperationResult> DeleteAsync(Guid id);
        Task<OperationResult> UpdateAsync(TargetAudience producer);
    }
}
