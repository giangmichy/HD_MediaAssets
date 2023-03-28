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
    public class GeneralReportViewComponent : ViewComponent
    {
       
        private IContentsManager _contentsManager;
        private IProgrammeManager _programme;

        public GeneralReportViewComponent(
            IContentsManager contentsManager,
            IProgrammeManager programme
            )
        {
            _contentsManager = contentsManager;

            _programme = programme;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
           
            var contentTotal = (await _contentsManager.QueryAsync()).ToList().Where(m=>m.Status != MediaAssets.MediaStatus.Purged && m.Status != MediaAssets.MediaStatus.Removed).ToList().Count();
            var contentToday = (await _contentsManager.QueryAsync()).ToList().Where(m => m.CreatedDate.DateTime.Date == DateTime.Now.Date && (m.Status != MediaAssets.MediaStatus.Purged && m.Status != MediaAssets.MediaStatus.Removed)).Count();
            var contentThisYear = (await _contentsManager.QueryAsync()).ToList().Where(m => m.CreatedDate.DateTime.Year == DateTime.Now.Year && (m.Status != MediaAssets.MediaStatus.Purged && m.Status != MediaAssets.MediaStatus.Removed)).Count();
            var contents = (await _contentsManager.QueryAsync()).ToList().Where(m=>m.Status != MediaAssets.MediaStatus.Purged && m.Status != MediaAssets.MediaStatus.Removed).OrderByDescending(m=>m.CreatedDate).Take(100).Select(m=> new GeneralReportContent { Id=m.Id,Name=m.Name,Programme=m.Programme.Name,CreatedUser=m.CreatedUser,CreatedDate=m.CreatedDate.DateTime});
            var model = new GeneralReportModel
            {
                ContentTotal = contentTotal,
                ContentCreatedThisYear=contentThisYear,
                ContentCreatedToday=contentToday,
                ContentsRecent=contents


            };
            return View(model);
        }
      

    }
}
