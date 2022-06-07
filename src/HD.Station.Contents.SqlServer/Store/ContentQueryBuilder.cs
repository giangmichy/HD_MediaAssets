using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Workflow;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Stores
{
    public class ContentQueryBuilder : IContentQueryBuilder
    {
        private IQueryable<Content> query;
        private ContentsDbContext _dbContext;
        private bool includeProgramme = false, includeSubjects = false, includeOU = false;

        public ContentQueryBuilder(ContentsDbContext dbContext)
        {
            _dbContext = dbContext;
            query = dbContext.Contents;
        }

        public IContentQueryBuilder AnyAssetByTypes(IEnumerable<Guid> assetTypeIds = null, IEnumerable<Guid> exceptAssetTypeIds = null)
        {
            var anyAssetType = assetTypeIds == null;
            var notExcept = exceptAssetTypeIds == null;
            query = query.Where(c => _dbContext.Set<Asset>().Any(a => a.ContentId == c.Id && c.Status != MediaStatus.Purged && c.Status != MediaStatus.Removed
                && (anyAssetType || assetTypeIds.Contains(a.AssetTypeId.Value))
                && (notExcept || !exceptAssetTypeIds.Contains(a.AssetTypeId.Value)))
            );
            return this;
        }

        public IContentQueryBuilder FilterByActivities(IEnumerable<Guid> activityIds, IEnumerable<TaskState> statuses, string user = null)
        {
            var anyUser = string.IsNullOrEmpty(user);
            var activities = _dbContext.Set<ActivityRunningModel>().Where(ca => activityIds.Contains(ca.ActivityId)
                && statuses.Contains(ca.State)
                && (anyUser || ca.CreatedUser == user))
                .Select(ca => ca.ContentId);

            query = query
                .Where(ca => activities.Contains(ca.Id));
            return this;
        }

        public IContentQueryBuilder FilterByApprovals(IEnumerable<Guid> activityIds, IEnumerable<ApprovalStatus> statuses, string user = null)
        {
            var taskStates = statuses.SelectMany(s => s == ApprovalStatus.Accepted ? new TaskState[] { TaskState.Succeeded }
                : s == ApprovalStatus.Rejected ? new TaskState[] { TaskState.Failed }
                : s == ApprovalStatus.Pending ? new TaskState[] { TaskState.Pending, TaskState.Processing }
                : new TaskState[] { TaskState.Empty }
            );
            var anyUser = string.IsNullOrEmpty(user);
            var approvals = _dbContext.Set<ContentApproval>().Where(ca => activityIds.Contains(ca.ActivityId.Value)
                && taskStates.Contains(ca.State)
                && (anyUser || ca.CreatedUser == user))
                .Select(ca => ca.ContentId);
            query = query
                .Where(c => approvals.Contains(c.Id));
            return this;
        }

        public IContentQueryBuilder FilterByOrgUnits(IEnumerable<Guid> groupIds)
        {
            var anyGroup = groupIds == null || !groupIds.Any();
            if (anyGroup)
            {
                return this;
            }

            //var contentOrgUnit = _dbContext.Set<ContentOrganizationalUnit>()
            //    .Where(co => groupIds.Contains(co.OrganizationalUnitId));
            //query = query.Where(c => contentOrgUnit.Select(co => co.ContentId).Contains(c.Id));

            query = query.Where(c => c.OUId.HasValue && groupIds.Contains(c.OUId.Value));
            
            return this;
        }


        public IContentQueryBuilder FilterByProgrammes(IEnumerable<Guid> ids)
        {
            query = query.Where(c => ids.Contains(c.ProgrammeId));
            return this;
        }

        public IContentQueryBuilder FilterBySubjects(IEnumerable<Guid> ids)
        {
            var anySubject = ids == null || !ids.Any();
            if (anySubject)
            {
                return this;
            }
            var contentSubjects = _dbContext.ContentSubjects.Where(cs => ids.Contains(cs.SubjectId));
            query = query.Where(c => contentSubjects.Select(cs => cs.ContentId).Contains(c.Id));
            return this;
        }

        public IContentQueryBuilder FilterByTypes(IEnumerable<Guid> ids)
        {
            query = query.Where(c => !c.ContentTypeId.HasValue || ids.Contains(c.ContentTypeId.Value));
            return this;
        }


        public IContentQueryBuilder HasAuthor(string user)
        {
            query = query.Where(c => c.CreatedUser == user);
            return this;
        }

        public IContentQueryBuilder NonAsset()
        {
            query = query.Where(c => !_dbContext.Set<Asset>().Any(a => a.ContentId == c.Id));
            return this;
        }


        public IContentQueryBuilder IncludeProgramme()
        {
            includeProgramme = true;

            return this;
        }
        private Content Map(Content content, Programme programme, IEnumerable<ContentSubject> contentSubjects, Groups contentOU)
        {
            if (includeProgramme)
            {
                content.Programme = programme;
            }
            if (includeSubjects)
            {
                content.ContentSubjects = contentSubjects.ToArray();
            }
            //if (includeOU && contentOUs!=null)
            //{
            //    content.ContentOrganizationalUnits = contentOUs.ToArray();
            //}
            if (includeOU)
            {
                content.Group = contentOU;
            }
            return content;
        }
        

        public IContentQueryBuilder IncludeSubjects()
        {
            includeSubjects = true;
            return this;
        }
        

        public IContentQueryBuilder IncludeOrgUnits()
        {
            includeOU = true;
            return this;
        }

        public IQueryable<Content> GetQuery()
        {
            return query;
        }

        public IEnumerable<Content> GetQueryResult(IQueryable<Content> queryable, int take, int skip = 0)
        {
            if(take<=0 || skip < 0)
            {
                throw new ArgumentOutOfRangeException();
            }
            queryable = (from c in queryable.Skip(skip).Take(take)
                         join p in _dbContext.Programmes on c.ProgrammeId equals p.Id into programmes
                        from programme in programmes.DefaultIfEmpty()
                        join g in _dbContext.Set<Groups>() on c.OUId equals g.Id into contentOUs
                        from ou in contentOUs.DefaultIfEmpty()
                        join cs in _dbContext.ContentSubjects on c.Id equals cs.ContentId into contentSubjects
                        
                        select Map(c, programme, contentSubjects, ou)
                        )
                        ;

            var rs = queryable.ToList();

            //if (includeOU)
            //{
            //    var orgUnits = _dbContext.ContentOrganizationalUnits.Where(co => rs.Select(c => c.Id).Contains(co.OrganizationalUnitId)).ToList();
                
            //    return rs.Select(c => {
            //        c.ContentOrganizationalUnits = orgUnits.Where(co=> co.ContentId==c.Id).ToArray();
            //        return c; });
            //}
            return rs;
        }
    }
}
