using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.Manager {
    public class ContentTypeManager : ManagerBase<ContentType, Guid>, IContentTypeManager {        
        public ContentTypeManager(IServiceProvider serviceProvider, IContentTypeStore contentRepository) : base(serviceProvider, contentRepository) {
           
        }

        public async Task<IQueryable<ContentType>> GetAllAsync() {
            return await base.QueryAsync();
        }
        public async Task<(OperationResult State, ContentType Value)> GetAsync(Guid id) {
            return await base.GetByIdAsync(id);
        }
        public async Task<(OperationResult State, ContentType Value)> CreateAsync(ContentType contentType) {
            return await base.AddAsync(contentType);
        }
        public override async Task<OperationResult> UpdateAsync(ContentType producer) {
            return await base.UpdateAsync(producer);
        }
        public async Task<OperationResult> DeleteAsync(Guid id) {
            return await base.DeleteByIdAsync(id);
        }
        
    }
}
