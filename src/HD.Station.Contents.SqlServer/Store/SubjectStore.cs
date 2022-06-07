using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Stores {
    [Service(ServiceType = typeof(ISubjectStore))]
    public class SubjectStore : StoreBase<Subject, Guid>, ISubjectStore {
        public SubjectStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }

        public async override Task<Subject> GetByIdAsync(Guid id) {
            return await Query().Include(a => a.ContentSubjects).Where(a => a.Id == id).FirstOrDefaultAsync();

        }
        public override IQueryable<Subject> Query() {
            return base.Query().Include(a => a.ContentSubjects);
        }
    }
}
