using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using HD.MediaAssets.Web.Services;
using HD.MediaAssets.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.MediaAssets.ApplicationCore.Entities;

namespace HD.MediaAssets.Web.Features.Manager
{
	[Area("Manager")]
	[Authorize]
	public class TVCScriptController : Controller
	{
		private ISpotBlockService _spotBlockService;
		public TVCScriptController(ISpotBlockService spotBlockService) {

			_spotBlockService = spotBlockService;
		}
		[HttpGet]
		public IActionResult Index()
		{
			return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(TVCScriptViewModel model)
        {
            return View();
        }
    }
}