using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Models;
using HD.Station.Security;
using HD.Workflow;
using HD.Workflow.Data;

namespace HD.Station.Contents {
    public interface IContentsManager : IManager<Content, Guid> {
        ClaimsPrincipal User { get; }
        ContentOptions Options { get; }
        Task<IQueryable<Content>> GetAllAsync();
        Task<(OperationResult State, Content Value)> GetAsync(Guid producerId);
        Task<(OperationResult State, Content Value)> CreateAsync(Content producer, ContentCreateOptions options);
        Task<OperationResult> CreateRangeAsync(IEnumerable<Content> producer, Guid diagramId);
        Task<OperationResult> DeleteAsync(Guid id);
        //Task<OperationResult> UpdateAsync(Content producer);
        //Task<IQueryable<Content>> GetContentsHasFileAsync();
        Task<IQueryable<Content>> GetContentsWithoutFileAsync();
        Task<List<string>> GetPreviewUrlsByContentIdAsync(Guid contentId);
        Task<List<string>> GetUrlsByContentAndTypeAsync(Guid contentId, Guid assetTypeId, Guid? accessZoneId = null);
        Task<List<AssetViewModel>> GetProductionsByContentIdAsync(Guid contentId, Guid? accessZoneId = null);
        Task<List<AssetViewModel>> GetBroadcastsByContentIdAsync(Guid contentId, Guid? accessZoneId = null);
        Task<IQueryable<Content>> GetContentsHasLowresAsync();
        Task<IQueryable<Content>> GetContentsHasDeletedRequestAsync();
        Task<IQueryable<Content>> GetContentsOfCurrentUserAsync();
        Task<IEnumerable<WorkflowDiagram>> GetWorkflowsWithProgrammeAsync(Guid? programmeId, ExternalType externalType = ExternalType.Content);
        Task<IEnumerable<Programme>> GetProgrammesWithWorkflowAsync(Guid? workflowId);
        Task<string> GenerateCodeAsync(Guid programmeId);
        Task<OperationResult> CheckCreatePermission(Content content);
        bool CheckContentHasFile(Guid contentId);
        List<Activity> GetActivitiesIdFromProvidersString(string providersString);
        List<Activity> GetActivitiesIdFromProviders(Guid[] providers);
        Task<IQueryable<Content>> GetQueryByFilterProfileAsync(ContentFilterProfile filterProfile, FilterModel filterModel = null, string materialStatus = null, params Guid[] censorshipProviders);
        Task<IQueryable<Content>> GetQueryByFilterProfileAsync(ContentFilterProfile filterProfile, FilterModel filterModel = null, string materialStatus = null, Guid[] assetTypeIds=null, params Guid[] censorshipProviders);


        IQueryable<Content> QueryByGroups(IEnumerable<Guid> groupIds);

        Task<bool> IsContentApprovedAsync(Guid id);

        Task<IQueryable<Content>> FilterByApprovalAsync(IQueryable<Content> query, IEnumerable<Guid> activitiesId, IEnumerable<ApprovalStatus> statuses, string user = null);

        Task<IQueryable<Content>> FilterByActivityAsync(IQueryable<Content> query, IEnumerable<Guid> activitiesId, IEnumerable<TaskState> statuses, string user = null);

        Task<IQueryable<Content>> FilterByOrgUnitAsync(IQueryable<Content> query, IEnumerable<Guid> orgUnitIds);
        Task<OperationResult> DeletePermanentlyAsync(Guid id, bool deleteAssetPermanently, bool force);
        Task<OperationResult> UpdateRangeAsync(IEnumerable<Content> data);
        Task<OperationResult> DeleteRangeAsync(IEnumerable<Content> data);
        Task<OperationResult> SetOrganizationalUnitAsync(Guid id, Guid orgUnitId);
        //Task<IEnumerable<Content>> LoadOrganizationalUnitsAsync(IEnumerable<Content> contents);

        Task<OperationResult> UpdateLiveStatusAsync(Guid id, bool isLive);
        Task<OperationResult> MarkAsArchivedAsync(params Guid[] ids);

        Task<OperationResult> AddRunLogAsync(ContentRunLogs contentRun);
        Task<(OperationResult State, IQueryable<ContentRunLogs> Data)> GetRunLogsAsync(Guid id);

        Task<IEnumerable<(Asset asset, AssetDownload history)>> GetDownloadHistoryOfContentAsync(Guid id);
        Task<OperationResult> UpdateMaterialStatusAsync(Content content, string state);
        Task<OperationResult> SetThumbnailAssetIdAsync(Guid id, Guid assetId);
        Task<IQueryable<Content>> GetContentsByUserAsync(string startDate, string endDate,Guid ?programId);
        Task<IQueryable<Content>> GetContentsOfCurrentUserForComponentAsync(string user);
        Task<OperationResult> PreCreateCheckAsync(Content content); 
        Task<OperationResult> RestoreMultipleByStatusAsync(Guid[] ids);
        Task<bool> IsApproverAsync(Guid[] providersId);
    }

    public static class ContentManager
    {
        public static Task<OperationResult> DeletePermanentlyAsync(this IContentsManager manager, Guid id, bool deleteAssetPermanently)
            => manager.DeletePermanentlyAsync(id, deleteAssetPermanently, false);

        public static Task<OperationResult> DeletePermanentlyAsync(this IContentsManager manager, Guid id)
            => manager.DeletePermanentlyAsync(id, false);

        public static Task<(OperationResult State, Content Value)> CreateAsync(this IContentsManager manager, Content content)
            => manager.CreateAsync(content, new ContentCreateOptions());

        public static IDictionary<Guid, IEnumerable<Guid>?> GetAuthorizedResources(this IContentsManager manager, IEnumerable<Activity> activities, string claimPerfix)
        {
            try
            {
                var claimsPrincipal = manager.User;
                if(claimsPrincipal.IsAdministrator() || claimsPrincipal.IsGod())
                {
                    //only administrator or god have dict with IEnumarable<Guid> is empty, other users must have one or more assinged claims
                    return activities.ToDictionary(a => a.Id, a => default(IEnumerable<Guid>?));
                }
                return activities.Where(a => claimsPrincipal.HasClaim(c => c.Type.Equals(claimPerfix +"#"+ a.Key, StringComparison.OrdinalIgnoreCase)))
                    .ToDictionary(a => a.Id, a => claimsPrincipal.FindAll(c => c.Type.Equals(claimPerfix + "#" + a.Key, StringComparison.OrdinalIgnoreCase)).GetGuidValues().Where(id => id!=Guid.Empty).Distinct())
                    .Where(kvp => kvp.Value.Any())
                    .ToDictionary(kvp => kvp.Key, kvp => (IEnumerable<Guid>?) kvp.Value);
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        public static IDictionary<Guid, IEnumerable<Guid>?> GetActivityProgrammes(this IContentsManager manager, IEnumerable<Activity> activities)
            => manager.GetAuthorizedResources(activities, "hd:station:resource:programme");
        public static IDictionary<Guid, IEnumerable<Guid>?> GetActivityGroups(this IContentsManager manager, IEnumerable<Activity> activities)
            => manager.GetAuthorizedResources(activities, "hd:station:resource:group");

        public static List<Activity> GetAuthorizedActivities(this IContentsManager manager, IEnumerable<Activity> activities)
        {
            try
            {
                var claimsPrincipal = manager.User;
                if (claimsPrincipal.IsAdministrator() || claimsPrincipal.IsGod())
                {
                    //only administrator or god have dict with IEnumarable<Guid> is empty, other users must have one or more assinged claims
                    return activities.ToList();
                }
                return activities.Where(a =>
                    claimsPrincipal.HasClaim(c => c.Type.Equals("hd:station:resource:programme#" + a.Key, StringComparison.OrdinalIgnoreCase))
                    && claimsPrincipal.HasClaim(c => c.Type.Equals("hd:station:resource:group#" + a.Key, StringComparison.OrdinalIgnoreCase))
                    ).ToList()
                    ;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
