using HD.AspNetCore.Authorization;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.Metadata.V2;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.Demo.Features
{
    [Area("MediaAssets")]
    [AllowAuthenticated]
    public class DemoController : Controller
    {
        public DemoController()
        {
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

        [HttpGet]
        public async Task<IActionResult> QueryAsync([FromServices] IContentStore contentStore, [FromServices] ContentsDbContext dbContext)
        {
            var query = await contentStore.FilterPropertyAsync(dbContext.Contents, "HasContentPayment", true.ToString());
            var count = await query.CountAsync();
            return Json(count);
        }
    }
}
