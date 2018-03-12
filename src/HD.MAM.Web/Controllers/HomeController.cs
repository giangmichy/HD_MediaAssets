using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using HD.MAM.Web.Features.Manager;
using Microsoft.Extensions.Logging;
using HD.MAM.Web.Models;

namespace HD.MAM.Web.Controllers
{
//	[Authorize]
    public class HomeController : MAMController
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";

            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
        public IActionResult Subscribe()
        {
            return View();
        }
    }
}
