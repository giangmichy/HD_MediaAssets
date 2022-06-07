using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using HD.AspNetCore.Authorization;
using HD.Station.Contents;

using HD.Station.Security;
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
    


    }
}
