using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.TVAD.Web.Features.Tools.PermissionType
{
    [Area("Tools")]
    public class PermissionTypeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
