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
    public class ApprovedContentsReportViewComponent : ViewComponent
    {
       
        private IContentsManager _contentsManager;
        private IProgrammeManager _programme;
        private IContentApprovalManager _contentApproval;

        public ApprovedContentsReportViewComponent(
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
            var result = (await _contentApproval.QueryAsync()).ToList();
            var total = result.Where(m => m.CreatedDate.Year == datenow.Year).Count();
            IDictionary<string, int> groupContentByYear = new Dictionary<string, int>();
            DateTime startDate = new DateTime(datenow.Year, 1, 1);

            while (startDate < datenow)
            {

                var countByMonth = result.Where(m => m.CreatedDate.Year == datenow.Year && m.CreatedDate.Month == startDate.Month).Count();
                if (total != 0)
                {

                    groupContentByYear.Add(startDate.Month.ToString(), countByMonth);
                }
                else
                {
                    groupContentByYear.Add(startDate.Month.ToString(), 0);
                }
                startDate = startDate.AddMonths(1);
            }
            var countsOfDay = result.Where(m => m.CreatedDate.Year == datenow.Year && m.CreatedDate.Month == datenow.Month && m.CreatedDate.Day == datenow.Day).Count();
            var countsOfMonth = result.Where(m => m.CreatedDate.Month == datenow.Month && m.CreatedDate.Year == datenow.Year).Count();
            var countsOfYear = result.Where(m => m.CreatedDate.Year == datenow.Year).Count();
            var model = new ContentReportEditModel
            {
                CountOfDay = countsOfDay,
                CountOfMonth = countsOfMonth,
                CountOfYear = countsOfYear

            };
            model.GroupContentByYear = groupContentByYear;



            return View(model);
         
        }


    }
}
