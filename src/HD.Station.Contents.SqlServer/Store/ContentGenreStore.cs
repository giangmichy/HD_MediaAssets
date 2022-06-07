using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.SqlServer.Store
{
    public class ContentGenreStore : StoreBase<ContentGenre, Guid>, IContentGenreStore
    {
        public ContentGenreStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider)
        {
        }
        public async Task SetContentGenresAsync(Guid contentId, params Guid[] guids)
        {
            using (var trans = DbContext.Database.BeginTransaction())
            {
                var deleteSubjects = DbContext.Set<ContentGenre>().Where(s => s.ContentId == contentId && !guids.Contains(s.GenreId));
                DbContext.RemoveRange(deleteSubjects);
                var insertSubjects = DbContext.Set<Genre>().Where(s => guids.Contains(s.Id)
                    && !DbContext.Set<ContentGenre>().Where(cs => cs.ContentId == contentId).Select(cs => cs.GenreId).Contains(s.Id))
                    .Select(s => new ContentGenre { ContentId = contentId, GenreId = s.Id });
                DbContext.AddRange(insertSubjects);
                await DbContext.SaveChangesAsync();
                trans.Commit();
            }
        }
    }
}
