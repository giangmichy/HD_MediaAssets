using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HD.Station.Contents.Features.MAM.Embeded
{
    [Area("MAM")]
    public class EmbededController : Controller
    {
        public EmbededController()
        {

        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> IndexAsync(string url)
        {
            var model = new EmbededIndexViewModel
            {
                Url = url
            };
            return View(model);
        }
    }
}
