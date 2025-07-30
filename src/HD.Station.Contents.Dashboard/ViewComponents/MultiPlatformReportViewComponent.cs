using HD.AspNetCore.Authorization;
using HD.Station.Contents;
using HD.Station.Contents.Dashboard.ViewComponents.Models;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets.Models;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.AspNetCore.Mvc.Rendering;
namespace HD.Station.Dashboard.Mvc
{
    public class MultiPlatformReportViewComponent : ViewComponent
    {
        private IContentsManager _contentsManager;
        private IProgrammeGroupManager _programmeGroupManager;
        private IProgrammeManager _programme;

        public MultiPlatformReportViewComponent(IContentsManager contentsManager, IProgrammeManager programme)
        {
            _contentsManager = contentsManager;
            _programme = programme;
        }

        [AllowAuthenticated]
        public async Task<IViewComponentResult> InvokeAsync(Guid? contentTypeId, Guid? programmeGroupId, FilterModel filterModel, int skip = 0, int take = 6)
        {
            var contents = (await _contentsManager.GetQueryByFilterProfileAsync(ContentFilterProfile.None, filterModel, null, null))
               .Where(c => c.ContentTypeId == contentTypeId)
               .Where(p => !programmeGroupId.HasValue || p.Programme.ProgrammeGroupId == programmeGroupId)
               .OrderByDescending(c => c.CreatedDate)
               .Skip(skip)
               .Take(take)
               .ToList();
            var model = contents.Select(c => new MultiPlatformReportModel
            {
                ContentId = c.Id,
                Name = c.Name,
            }).ToList();
            return View(model);

        }
    }
}
