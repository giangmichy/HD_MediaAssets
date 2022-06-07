using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.MediaAssets;
using Microsoft.AspNetCore.Mvc;

namespace HD.Station.Contents.Features.MAM.Genres
{
	[Area("MAM")]
	public class ApiGenreController : Controller
    {
		private IGenreManager _genreManager;

		public ApiGenreController(IGenreManager genreManager)
		{
			_genreManager = genreManager;
		}

		[HttpGet]
        public IActionResult Index()
        {
            return View();
        }

	}
}
