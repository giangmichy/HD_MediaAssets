using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Workflow;

namespace HD.Station.Contents
{
    public interface IContentQueryBuilder
    {
        IEnumerable<Content> GetQueryResult(IQueryable<Content> queryable, int take, int skip=0);
        IQueryable<Content> GetQuery();
        IContentQueryBuilder FilterByProgrammes(IEnumerable<Guid> ids);
        IContentQueryBuilder FilterByTypes(IEnumerable<Guid> ids);
        IContentQueryBuilder FilterBySubjects(IEnumerable<Guid> ids);
        IContentQueryBuilder FilterByApprovals(IEnumerable<Guid> activityIds, IEnumerable<ApprovalStatus> statuses, string user = null);
        IContentQueryBuilder FilterByActivities(IEnumerable<Guid> activityIds, IEnumerable<TaskState> statuses, string user = null);
        IContentQueryBuilder FilterByOrgUnits(IEnumerable<Guid> groupIds);
        IContentQueryBuilder AnyAssetByTypes(IEnumerable<Guid> assetTypeIds = null, IEnumerable<Guid> exceptAssetTypeIds = null);
        IContentQueryBuilder NonAsset();
        IContentQueryBuilder HasAuthor(string user);


        IContentQueryBuilder IncludeProgramme();
        IContentQueryBuilder IncludeSubjects();
        IContentQueryBuilder IncludeOrgUnits();
    }
}
