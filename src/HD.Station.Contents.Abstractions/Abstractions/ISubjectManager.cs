using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;

namespace HD.Station.Contents {
    public interface ISubjectManager {
        Task<IQueryable<Subject>> GetAllAsync();
        Task<(OperationResult State, Subject Value)> GetAsync(Guid producerId);
        Task<(OperationResult State, Subject Value)> CreateAsync(Subject producer);
        Task<OperationResult> DeleteAsync(Guid id);
        Task<OperationResult> UpdateAsync(Subject producer);
    }
}
