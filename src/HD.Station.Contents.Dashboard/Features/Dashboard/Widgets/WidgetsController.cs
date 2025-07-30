using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using HD.AspNetCore.Authorization;
using HD.Station.Contents;
using HD.Station.MediaAssets.Models;
using HD.Station.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace HD.Station.Content.Features.Home.Dashboard
{
    [Area("Dashboard")]

    public class WidgetsController : Controller
    {
        private IContentsManager _contentsManager;
        public WidgetsController(IContentsManager contentsManager)
        {
            _contentsManager = contentsManager;

        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> SearchContentsAsync(string startDate, string endDate,Guid ?programId)
        {
           
            var rs = await _contentsManager.GetContentsByUserAsync(startDate, endDate, programId);
            return Json(rs);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> MultiplatformReportContentAsync(Guid? contentTypeId, Guid? programmeGroupId, FilterModel filterModel, int skip = 0, int take = 10)
        {
            try
            {

                var contents = (await _contentsManager.GetQueryByFilterProfileAsync(ContentFilterProfile.None, filterModel, null, null))
                //.Include(c => c.ContentSubjects).ThenInclude(cs => cs.Subject)
                //.Include(c => c.Programme)
                //.Include(c => c.Group)
                .Where(c => c.ContentTypeId == contentTypeId)
                .Where(p => !programmeGroupId.HasValue || p.Programme.ProgrammeGroupId == programmeGroupId)
                .OrderByDescending(c => c.CreatedDate)
                .Skip(skip)
                .Take(take)
                .ToList();

                return Json(contents);
            }
            catch (Exception)
            {

                throw;
            }
        }

    }
}
