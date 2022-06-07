using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.AspNetCore.Authorization;
using HD.Station.Metadata.V2;
using Microsoft.AspNetCore.Mvc;

namespace HD.Station.Contents.Demo.Features
{
    [Area("MediaAssets")]
    [AllowAuthenticated]
    public class DemoController : Controller
    {
        public DemoController() {
        }

        public async Task<IActionResult> IndexAsync([FromServices] IMetadataProvider metadataProvider)
        {
            var rs = await metadataProvider.GetMetadataFieldSetsAsync("MAM.Content", new Data.Content(), null, ComponentModel.FormMode.Create);
            return Json(rs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Contents.Data.Content());
        }

        [HttpPost]
        public IActionResult Create(Guid id)
        {
            var data = HttpContext.Request.Form;
            return Ok();
        }
    }
}
