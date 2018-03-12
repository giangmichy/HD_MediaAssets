using HD.MAM.Web.Features.Manager;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MAM.Web.Features.Managers.UserGroup
{
    [Area("Managers")]
    [Authorize]
    public class UserGroupController : MAMController
	{
        public IActionResult Index()
        {
            return View();
        }
    }
}
