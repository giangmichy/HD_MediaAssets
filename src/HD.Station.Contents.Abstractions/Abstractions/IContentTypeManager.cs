using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;

namespace HD.Station.Contents {
    public interface IContentTypeManager {
        Task<IQueryable<ContentType>> GetAllAsync();
        Task<(OperationResult State, ContentType Value)> GetAsync(Guid producerId);
        Task<(OperationResult State, ContentType Value)> CreateAsync(ContentType producer);
        Task<OperationResult> DeleteAsync(Guid id);
        Task<OperationResult> UpdateAsync(ContentType producer);        
    }
}
