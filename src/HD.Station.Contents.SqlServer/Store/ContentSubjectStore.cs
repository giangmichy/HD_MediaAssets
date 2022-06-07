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
    [Service(ServiceType = typeof(IContentSubjectStore))]
    public class ContentSubjectStore : StoreBase<ContentSubject, Guid>, IContentSubjectStore {
        public ContentSubjectStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }

        public async override Task<ContentSubject> GetByIdAsync(Guid id) {
            return await Query().Include(a=>a.Content).Include(a=>a.Subject).Where(a => a.Id == id).FirstOrDefaultAsync();

        }
        public override IQueryable<ContentSubject> Query() {
            return base.Query().Include(a => a.Content).Include(a => a.Subject);
        }

        public async Task SetContentSubjectsAsync(Guid contentId, params Guid[] guids)
        {
            using (var trans = DbContext.Database.BeginTransaction())
            {
                var deleteSubjects = DbContext.Set<ContentSubject>().Where(s => s.ContentId == contentId && !guids.Contains(s.SubjectId));
                DbContext.RemoveRange(deleteSubjects);
                var insertSubjects = DbContext.Set<Subject>().Where(s => guids.Contains(s.Id)
                    && !DbContext.Set<ContentSubject>().Where(cs => cs.ContentId == contentId).Select(cs => cs.SubjectId).Contains(s.Id))
                    .Select(s => new ContentSubject { ContentId=contentId, SubjectId=s.Id});
                DbContext.AddRange(insertSubjects);
                await DbContext.SaveChangesAsync();
                trans.Commit();
            }
        }
    }
}
