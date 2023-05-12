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

namespace HD.Station.Dashboard.Mvc
{
    public class ApprovedContentsViewComponent : ViewComponent
    {

        private IContentsManager _contentsManager;
        private IProgrammeManager _programme;
        private IContentApprovalManager _contentApproval;

        public ApprovedContentsViewComponent(
            IContentsManager contentsManager,
            IProgrammeManager programme,
            IContentApprovalManager contentApproval
            )
        {
            _contentsManager = contentsManager;

            _programme = programme;
            _contentApproval = contentApproval;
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


            ContentStatesReport model = new ContentStatesReport
            {
                Obj1 = new ObjectState(contentSuccessedApprovedByDay, contentProcessingApprovedByDay),
                Obj2 = new ObjectState(contentSuccessedApprovedByWeek, contentProcessingApprovedByWeek)

            };
            return View(model);

        }


    }
}
