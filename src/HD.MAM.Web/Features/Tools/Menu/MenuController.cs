using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace HD.TVAD.Web.Features.Tools.Menu
{
    [Area("Tools")]
    public class MenuController : Controller
	{
        public IActionResult Index()
        {
            return View();
        }
    }
}