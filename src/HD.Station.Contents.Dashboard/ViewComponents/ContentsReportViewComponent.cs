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

namespace HD.Station.Dashboard.Mvc
{
    public class ContentReportViewComponent : ViewComponent
    {
       
        private IContentsManager _contentsManager;
        private IProgrammeManager _programme;

        public ContentReportViewComponent(
            IContentsManager contentsManager,
            IProgrammeManager programme
            )
        {
            _contentsManager = contentsManager;

            _programme = programme;
        }
        //public async Task<IViewComponentResult> InvokeAsync()
        //{
        //    var datenow = DateTime.Now;
        //    var contents = await _contentsManager.GetContentsOfCurrentUserAsync();
        //    var total = contents.Count();          
        //    IDictionary<string, int> groupContentByYear = new Dictionary<string, int>();
        //    for (int i = -4; i <= 0; i++)
        //    {
                
        //        var countByYear = contents.Where(m => m.CreatedDate.Year == datenow.AddYears(i).Year).Count();
        //        if(total != 0)
        //        {
                     
        //            groupContentByYear.Add(datenow.AddYears(i).Year.ToString(), countByYear);
        //        }
        //        else
        //        {
        //            groupContentByYear.Add(datenow.AddYears(i).Year.ToString(), 0);
        //        }
               
                

        //    }
  
        //    var countsOfDay = contents.Where(m => m.CreatedDate.Year == datenow.Year && m.CreatedDate.Month == datenow.Month && m.CreatedDate.Day == datenow.Day).Count();
        //    var countsOfMonth = contents.Where(m => m.CreatedDate.Month == datenow.Month && m.CreatedDate.Year == datenow.Year).Count();
        //    var countsOfYear = contents.Where(m => m.CreatedDate.Year == datenow.Year).Count();
        //    var model = new ContentReportEditModel
        //    {
        //        CountOfDay = countsOfDay,
        //        CountOfMonth= countsOfMonth,
        //        CountOfYear=countsOfYear

        //    };
        //    model.GroupContentByYear = groupContentByYear;
        //    return View(model);
          
        //}
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var datenow = DateTime.Now;
            var username = HttpContext.User.GetName();
            var contents = await _contentsManager.GetContentsOfCurrentUserForComponentAsync(username);
            var total = contents.Where(m => m.CreatedDate.Year == datenow.Year).Count();
            IDictionary<string, int> groupContentByYear = new Dictionary<string, int>();
            DateTime startDate = new DateTime(DateTime.Now.Year, 1, 1);
            while (startDate < DateTime.Today)
            {
              
                var countByMonth = contents.Where(m => m.CreatedDate.Year == datenow.Year && m.CreatedDate.Month == startDate.Month).Count();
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

            var countsOfDay = contents.Where(m => m.CreatedDate.Year == datenow.Year && m.CreatedDate.Month == datenow.Month && m.CreatedDate.Day == datenow.Day).Count();
            var countsOfMonth = contents.Where(m => m.CreatedDate.Month == datenow.Month && m.CreatedDate.Year == datenow.Year).Count();
            var countsOfYear = contents.Where(m => m.CreatedDate.Year == datenow.Year).Count();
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
