using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.Contents.Models;
using HD.Station.HumanResource;
using HD.Station.MediaAssets.Models;
using HD.Workflow;
using HD.Workflow.Data;

namespace HD.Station.Contents.Stores
{
    public interface IContentStore : IStore<Content, Guid>
    {
        ContentOptions Options { get; set; }
        Task<Dictionary<Guid, int>> GetRudownPlayedCountAsync(List<Guid> contentIds);
        IQueryable<Content> GetAllPendingApprovalContents(List<Guid> activitiesId, List<Guid> programmesId);
        IQueryable<Content> GetAllApprovedContents(List<Guid> activitiesId, List<Guid> programmesId);

        IQueryable<Content> GetAllPendingUploadContents(List<Guid> activitiesId, List<Guid> programmesId);

        Task<long?> GetMaxNumberOfCodeAsync(Guid programmeId, Guid? ouId);
        Task<string> GetCodeByProgrammeAsync(Guid programmeId, Guid? ouId);

        Task<IEnumerable<Activity>> GetActivitiesByProviderAsync(IEnumerable<Guid> ids);
        Task<IEnumerable<Activity>> GetActivitiesByIdAsync(IEnumerable<Guid> ids);

        IQueryable<Content> FilterByApproval(IQueryable<Content> query, IEnumerable<Guid> activitiesId, IEnumerable<ApprovalStatus> statuses, string user = null, IEnumerable<Guid> programmeIds = null);

        /// <summary>
        /// Filter by approval state
        /// </summary>
        /// <param name="query">Source query</param>
        /// <param name="activityProgrammes">Dictionary with key is activity Id and value is enumerable of authorized programme Id</param>
        /// <param name="activityGroups">Dictionary with key is activity Id and value is enumerable of authorized group Id</param>
        /// <param name="statuses">Approve status to filter</param>
        /// <param name="user"></param>
        /// <returns></returns>
        IQueryable<Content> FilterByApproval(IQueryable<Content> query, IDictionary<Guid, IEnumerable<Guid>?> activityProgrammes, IDictionary<Guid, IEnumerable<Guid>?> activityGroups, IEnumerable<ApprovalStatus> statuses, string user = null);

        IQueryable<Content> FilterByActivity(IQueryable<Content> query, IEnumerable<Guid> activitiesId, IEnumerable<TaskState> statuses, string user = null);

        IQueryable<Content> FilterByProgamme(IQueryable<Content> query, IEnumerable<Guid> programmesId);
        IQueryable<Content> FilterByProgamme(IQueryable<Content> query, IQueryable<Programme> programmes);

        IQueryable<Content> FilterByAssetType(IQueryable<Content> query, IEnumerable<Guid> assetTypesId = null, IEnumerable<Guid> exceptAssetTypesId = null);

        IQueryable<Content> FilterNonAsset(IQueryable<Content> query);

        IQueryable<Content> FilterByAuthor(IQueryable<Content> query, string user);
        IQueryable<Content> FilterByAuthorWithDate(IQueryable<Content> query, string user, string startDate, string endDate, Guid? programId);

        IQueryable<Content> FilterByOrgUnit(IQueryable<Content> query, IEnumerable<Guid> groupIds);

        Task DeletePermanentlyAsync(Guid id);
        Task UpdateRangeAsync(IEnumerable<Content> data);
        IQueryable<Content> QueryContentOnly();

        Task<IQueryable<Content>> FilterByTextAsync(string filterText = null);
        Task<IQueryable<Content>> FilterByTextAsync(FilterModel filterModel);
        Task<IQueryable<Content>> FilterByTextAsync(FilterModel filterModel, string materialStatus);
        Task<IQueryable<Content>> QueryWithMaterialStatusAsync(string materialStatus);
        Task UpdateLiveStatusAsync(Guid id, bool isLive);

        Task<IEnumerable<ContentApproval>> GetApprovalStatesByProvidersAsync(Guid id, params Guid[] providerIds);
        Task<IEnumerable<ContentApproval>> GetApprovalStatesAsync(Guid id, params Guid[] activityIds);

        Task<Content> RunCountAsync(Guid id, DateTimeOffset dateTime);
        Task<Content> SetRunCountAsync(Guid id, int count, DateTimeOffset? dateTime);

        Task<IQueryable<Content>> FilterRequestMaterialStatusAsync(IQueryable<Content> query, string material = null);
        Task<IQueryable<Content>> FilterPropertyAsync(IQueryable<Content> query, string propertyName, string propertyValue = null, bool exactly = true, bool includeNullValue = false);
        Task<OperationResult> UpdateMaterialStatusAsync(Content content, string state);
        [Obsolete("Consider using UpdatePropertiesAsync(Guid contentId, IDictionary<string, object> parameters)", false)]
        Task<OperationResult> UpdatePropertiesAsync(Content content);
        Task<OperationResult> UpdatePropertiesAsync(Guid contentId, IDictionary<string, object> parameters);

        Task<OperationResult> UpdateIncludeCodeAsync(Content content);
        Task<IQueryable<Content>> GetContentsOfCurrentUserForComponentAsync(string user);
        Task<OperationResult> RestoreMultipleByStatusAsync(Guid[] ids);
        Task<IEnumerable<ContentArchivePackageSizeModel>> GetContentArchiveLocationPackageSizeAsync(List<Guid> contentIds, List<Guid> assetTypeIds);
        Task<IEnumerable<ContentArchivePackageSizeModel>> GetContentArchiveTapePackageSizeAsync(List<Guid> contentIds, List<Guid> assetTypeIds);
        Task<IEnumerable<ContentArchivePackageSizeModel>> GetProgrammeArchiveLocationPackageSizeAsync(List<Guid> programmeIds, List<Guid> assetTypeIds, DateTimeOffset startDate, DateTimeOffset endDate);
        Task<IEnumerable<ContentArchivePackageSizeModel>> GetProgrammeArchiveTapePackageSizeAsync(List<Guid> programmeIds, List<Guid> assetTypeIds, DateTimeOffset startDate, DateTimeOffset endDate);
        Task<IQueryable<Content>> FilterMaterialStatusAsync(DateTimeOffset? start, DateTimeOffset? end,
            string? materialStatus = null, Guid? departmentId = null, List<string>? users = null, string defaultMaterialStatus = "SceneReview");
        Task<OperationResult> AddVodSyncDataAsync(Guid contentId);
    }

    public static class ContentStoreExtensions
    {

        public static async Task<(OperationResult State, Content Value)> AddAsync(this IContentStore store, Content entity, ContentCreateOptions options)
        {
            try
            {
                if (!(options?.KeepCode ?? false))
                {
                    entity.Code = null;
                }
                if (!(options?.KeepCreateDate ?? false))
                {
                    entity.CreatedDate = DateTimeOffset.Now;
                }
                if (options?.RequestMaterial ?? false)
                {
                    var contentMaterial = new ContentMaterialModel(entity);

                    contentMaterial.MaterialStatus = store.Options.DefaultMaterialStatus;
                    contentMaterial.MaterialStatusLastModified = DateTimeOffset.Now;
                    contentMaterial.MaterialStatusModifiedUser = entity.CreatedUser;
                    entity.Properties = contentMaterial.Properties;
                }
                return await store.AddAsync(entity);
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }
        
    }

}
