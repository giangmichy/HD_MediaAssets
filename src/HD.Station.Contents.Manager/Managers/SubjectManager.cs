using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.Manager {
    public class SubjectManager : ManagerBase<Subject, Guid>, ISubjectManager {

        //private ISubjectStore _contentRepository;
        public SubjectManager(IServiceProvider serviceProvider, ISubjectStore subjectStore) : base(serviceProvider, subjectStore) {
            
        }

        public async Task<IQueryable<Subject>> GetAllAsync() {
            return await base.QueryAsync();
        }
        public async Task<(OperationResult State, Subject Value)> GetAsync(Guid id) {
            return await base.GetByIdAsync(id);            
        }
        public async Task<(OperationResult State, Subject Value)> CreateAsync(Subject subject) {
            return await base.AddAsync(subject);
        }
        public override async Task<OperationResult> UpdateAsync(Subject producer) {
            return await base.UpdateAsync(producer);
        }
        public async Task<OperationResult> DeleteAsync(Guid id) {
            return await base.DeleteByIdAsync(id);
        }
    }
}
