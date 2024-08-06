using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents;
using HD.Station.Contents.Dashboard.ViewComponents.Models;
using HD.Station.Security;
using HD.Station.Security.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using HD.Station.Contents.Dashboard.Extensions;
using Microsoft.Extensions.Options;
using HD.Station.Contents.Stores;
using HD.Workflow;

namespace HD.Station.Dashboard.Mvc
{
    public class ApprovedContentsViewComponent : ViewComponent
    {
        private IContentsManager _contentsManager;
        private IContentStore _contentStore;
        private IProgrammeManager _programme;
        private IContentApprovalManager _contentApproval;
        private IOptionsSnapshot<ContentOptions> _contentOptions;
        private IActivityStore _activityStore;


        public ApprovedContentsViewComponent(
            IContentStore contentStore,
            IContentsManager contentsManager,
            IProgrammeManager programme,
            IContentApprovalManager contentApproval,
            IOptionsSnapshot<ContentOptions> contentOptions,
            IActivityStore activityStore
            )
        {
            _contentStore = contentStore;
            _contentsManager = contentsManager;
            _programme = programme;
            _contentApproval = contentApproval;
            _contentOptions = contentOptions;
            _activityStore = activityStore;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var datenow = DateTime.Now;
            //var dateString = "12/16/2020 0:00:02 AM";
            //var datenow = DateTime.Parse(dateString, System.Globalization.CultureInfo.InvariantCulture);
            var result = (await _contentApproval.QueryAsync()).Select(m => new { CreatedDate = m.CreatedDate, State = m.State }).ToList();
            var resultByDay = result.Where(m => m.CreatedDate.Year == datenow.Year && m.CreatedDate.Month == datenow.Month && m.CreatedDate.Day == datenow.Day).ToList();
            var contentSuccessedApprovedByDay = resultByDay.Where(m => m.State == Workflow.TaskState.Succeeded).Count();
            var contentProcessingApprovedByDay = resultByDay.Where(m => m.State == Workflow.TaskState.Processing).Count();
            var startDayOfWeek = DateTime.Now.FirstDayOfWeek();
            var endDayOfWeek = DateTime.Now.LastDayOfWeek();
            //var startDayOfWeek = datenow.FirstDayOfWeek();
            //var endDayOfWeek = datenow.LastDayOfWeek();

            var resultByWeek = result.Where(m => m.CreatedDate >= startDayOfWeek && m.CreatedDate <= endDayOfWeek);
            var contentSuccessedApprovedByWeek = resultByWeek.Where(m => m.State == Workflow.TaskState.Succeeded).Count();
            var contentProcessingApprovedByWeek = resultByWeek.Where(m => m.State == Workflow.TaskState.Processing).Count();
            var newsProviders = _contentOptions.Value.Workflow?.NewsCensorProviders ?? new Guid[] { new Guid("aae91bdc-b0c0-e711-8458-00155d0a2e00") };
            var mediaProviders =  _contentOptions.Value.Workflow?.MediaCensorProviders;
            var activitiesNews = newsProviders != null ? _activityStore.Query().Where(a => newsProviders != null && newsProviders.Contains(a.ActivityProviderId)).ToList() : null;
            var activityProgrammesNews = activitiesNews != null ? _contentsManager.GetActivityProgrammes(activitiesNews) : new Dictionary<Guid,IEnumerable<Guid>>();
            var activityGroupsNews = activitiesNews != null ? _contentsManager.GetActivityGroups(activitiesNews) : new Dictionary<Guid, IEnumerable<Guid>>();
            var activitiesMedia = mediaProviders != null ? _activityStore.Query().Where(a => mediaProviders != null && mediaProviders.Contains(a.ActivityProviderId)).ToList() : null;
            var activityProgrammesMedia = activitiesMedia != null ? _contentsManager.GetActivityProgrammes(activitiesMedia) : new Dictionary<Guid, IEnumerable<Guid>>();
            var activityGroupsMedia = activitiesMedia != null ?  _contentsManager.GetActivityGroups(activitiesMedia) : new Dictionary<Guid, IEnumerable<Guid>>();
            var queries =  _contentStore.Query().Where(a => a.Status != MediaStatus.Removed && a.Status != MediaStatus.Purged);
            var newsNeedApprove = (_contentStore.FilterByApproval(queries, activityProgrammesNews, activityGroupsNews, new ApprovalStatus[] { ApprovalStatus.Pending, ApprovalStatus.Pending }, null)).Count();
            var mediaNeedApprove = (_contentStore.FilterByApproval(queries, activityProgrammesMedia, activityGroupsMedia, new ApprovalStatus[] { ApprovalStatus.Pending, ApprovalStatus.Pending }, null)).Count();



            ContentStatesReport model = new ContentStatesReport
            {
                Obj1 = new ObjectState(contentSuccessedApprovedByDay, contentProcessingApprovedByDay),
                Obj2 = new ObjectState(contentSuccessedApprovedByWeek, contentProcessingApprovedByWeek),
                NewsPendingMyApprove = newsNeedApprove,
                MediaPendingMyApprove = mediaNeedApprove

            };
            return View(model);

        }


    }
}
