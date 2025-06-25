using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Store
{
    public class ContentTagStore : StoreBase<ContentHasTags, Guid>, IContentTagStore
    {
        public ContentTagStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider)
        {
        }
        public async Task<IEnumerable<HashTag>> GetContentTagsAsync(Guid contentId)
        {
            return await DbContext.Set<ContentHasTags>().Where(at => at.ContentId == contentId)
                .Select(at => at.HashTag)
                .ToListAsync(CancellationToken);
        }

        public async Task<IEnumerable<HashTag>> GetHashTagsAsync(params string[] exclude)
        {
            return await DbContext.Set<HashTag>().Where(t => !exclude.Any() || !exclude.Contains(t.Title))
                .ToListAsync(CancellationToken);
        }

        public async Task<HashTag> AddIfNotExistsAsync(string tag)
        {
            var model = DbContext.Set<HashTag>().Where(t => t.Title == tag);
            if (model.Any())
            {
                return await model.FirstOrDefaultAsync(CancellationToken);
            }
            else
            {
                var entry = DbContext.Add(new HashTag
                {
                    Title = tag
                });
                await DbContext.SaveChangesAsync(CancellationToken);
                return entry.Entity;
            }
        }

        public async Task HashTagsAsync(bool isSetMode, IEnumerable<Guid> contentIds, params HashTag[] tags)
        {
            if (tags == null || !tags.Any() || contentIds == null || !contentIds.Any())
            {
                return;
            }
            var tagsTitle = tags.Select(t => t.Title);
            using (var tran = DbContext.Database.BeginTransaction())
            {
                var existingTags = DbContext.Set<HashTag>().Where(t => tagsTitle.Contains(t.Title)).Select(t => t.Title);
                var notExistingTags = tagsTitle.Where(t => !existingTags.Contains(t));

                if (notExistingTags.Any())
                {
                    var newTags = notExistingTags.Select(t => new HashTag
                    {
                        Title = t
                    });
                    DbContext.AddRange(newTags);
                    await DbContext.SaveChangesAsync();
                }
                tran.Commit();
            }

            using (var tran = DbContext.Database.BeginTransaction())
            {
                var existingTags = DbContext.Set<HashTag>().Where(t => tagsTitle.Contains(t.Title));
                foreach (var contentId in contentIds)
                {
                    var tagged = DbContext.Set<ContentHasTags>().Where(t => t.ContentId == contentId);
                    var newTags = existingTags.Where(t => !tagged.Select(t1 => t1.TagId).Contains(t.Id)).Select(t => new ContentHasTags
                    {
                        TagId = t.Id,
                        ContentId = contentId
                    });
                    DbContext.AddRange(newTags);
                    if (isSetMode)
                    {
                        var removedTags = tagged.Where(t => !existingTags.Select(t1 => t1.Id).Contains(t.TagId));
                        DbContext.RemoveRange(removedTags);
                    }
                }
                await DbContext.SaveChangesAsync();
                tran.Commit();
            }
        }

        public async Task RemoveHashTagsAsync(params string[] tags)
        {
            using (var tran = DbContext.Database.BeginTransaction())
            {
                var removedTags = DbContext.Set<HashTag>().Where(t => tags.Contains(t.Title));
                DbContext.RemoveRange(removedTags);
                await DbContext.SaveChangesAsync(CancellationToken);
                tran.Commit();
            }
        }

        public async Task UnHashTagsAsync(bool removeIfNotTagged, IEnumerable<Guid> contentIds, params HashTag[] tags)
        {
            if (tags == null || !tags.Any() || contentIds == null || !contentIds.Any())
            {
                return;
            }
            var tagsTitle = tags.Select(t => t.Title);
            using (var tran = DbContext.Database.BeginTransaction())
            {
                var existingTags = DbContext.Set<ContentHasTags>().Where(t => contentIds.Contains(t.ContentId) && tagsTitle.Contains(t.HashTag.Title));

                if (existingTags.Any())
                {
                    DbContext.RemoveRange(existingTags);
                    await DbContext.SaveChangesAsync(CancellationToken);
                }
                tran.Commit();
            }

            if (removeIfNotTagged)
            {
                var models = DbContext.Set<HashTag>().Where(t => tagsTitle.Contains(t.Title) && !DbContext.Set<ContentHasTags>().Any(at => at.TagId == t.Id));
                DbContext.RemoveRange(models);
                await DbContext.SaveChangesAsync(CancellationToken);
            }
        }
    }
}
