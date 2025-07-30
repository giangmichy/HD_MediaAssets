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
    public class GeneralProgrammeViewComponent : ViewComponent
    {

        private IContentsManager _contentsManager;
        private IProgrammeManager _programme;

        public GeneralProgrammeViewComponent(
            IContentsManager contentsManager,
            IProgrammeManager programme
            )
        {
            _contentsManager = contentsManager;

            _programme = programme;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var tvIdGr = new Guid("72cb3abd-f1d9-462c-810f-08d9d283f7fa");
            var brcastGr = new Guid("c2ab9b63-86c2-478e-8112-08d9d283f7fa");
            var prNewsIdGr = new Guid("09e3ef92-cc44-4d25-3f5d-08ddce8cb020");
            var elNewsIdGr = new Guid("66d91089-68ee-4eac-3f5e-08ddce8cb020");
            var tittokIdCt = new Guid("5cb61d30-1fe5-40e0-bed5-ef94e6d4c1e7");
            var facebookIdCt = new Guid("8076cc36-02fc-45ad-906b-d1fe7e1279fe");
            var youtubeIdCt = new Guid("d8bb0d4c-32cc-4922-9ba6-2da690a69d3c");

            var programmesTvIds = (await _programme.QueryAsync()).Where(m => m.ProgrammeGroupId == tvIdGr).Select(m => m.Id).ToList();
            var programmesBrcastIds = (await _programme.QueryAsync()).Where(m => m.ProgrammeGroupId == brcastGr).Select(m => m.Id).ToList();
            var programmesPrNewsIds = (await _programme.QueryAsync()).Where(m => m.ProgrammeGroupId == prNewsIdGr).Select(m => m.Id).ToList();
            var programmesElNewsIds = (await _programme.QueryAsync()).Where(m => m.ProgrammeGroupId == elNewsIdGr).Select(m => m.Id).ToList();

            var activesContent = (await _contentsManager.QueryAsync()).Where(m => m.Status == MediaStatus.New || m.Status == MediaStatus.Online || m.Status == MediaStatus.Invalid);
            var tvContents = activesContent.Where(m => programmesTvIds.Contains(m.ProgrammeId)).Count();
            var brcastContents = activesContent.Where(m => programmesBrcastIds.Contains(m.ProgrammeId)).Count();
            var prNewsContents = activesContent.Where(m => programmesPrNewsIds.Contains(m.ProgrammeId)).Count();
            var elNewsContents = activesContent.Where(m => programmesElNewsIds.Contains(m.ProgrammeId)).Count();
            var tiktokContents = activesContent.Where(m => m.ContentTypeId == tittokIdCt).Count();
            var facebookContents = activesContent.Where(m => m.ContentTypeId == facebookIdCt).Count();
            var youtubeContents = activesContent.Where(m => m.ContentTypeId == youtubeIdCt).Count();

            var report = new List<GeneralProgrammeViewComponentModel>();
            report.Add(new GeneralProgrammeViewComponentModel
            {
                Name = "Tin truyền hình",
                Count = tvContents
            });
            report.Add(new GeneralProgrammeViewComponentModel
            {
                Name = "Tin phát thanh",
                Count = brcastContents
            });
            report.Add(new GeneralProgrammeViewComponentModel
            {
                Name = "Báo in",
                Count = prNewsContents
            });
            report.Add(new GeneralProgrammeViewComponentModel
            {
                Name = "Báo điện tử",
                Count = elNewsContents
            });
            report.Add(new GeneralProgrammeViewComponentModel
            {
                Name = "Tiktok",
                Count = tiktokContents
            });
            report.Add(new GeneralProgrammeViewComponentModel
            {
                Name = "Facebook",
                Count = facebookContents
            });
            report.Add(new GeneralProgrammeViewComponentModel
            {
                Name = "Youtube",
                Count = youtubeContents
            });


            return View(report);
        }


    }
    public class GeneralProgrammeViewComponentModel
    {
        public int Count { get; set; }
        public string Name { get; set; }
    }
}
