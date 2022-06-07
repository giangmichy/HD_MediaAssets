using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents;
using HD.Station.Security;
using HD.Station.Security.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HD.Station.Dashboard.Mvc
{
    public class ContentsOfUserViewComponent : ViewComponent
    {
       
        private IContentsManager _contentsManager;
        private IProgrammeManager _programme;

        public ContentsOfUserViewComponent(
            IContentsManager contentsManager,
            IProgrammeManager programme
            )
        {
            _contentsManager = contentsManager;

            _programme = programme;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var programs = (await _programme.QueryAsync()).ToList();
            ViewBag.Programs = new SelectList(programs.Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Name }), "Value", "Text"); 
          
            var contents = await _contentsManager.GetContentsByUserAsync(null, null,null);
            ViewBag.Contents = contents;
            return View();
        }
      

    }
}
