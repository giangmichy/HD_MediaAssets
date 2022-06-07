using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents;
using HD.Station.Contents.Dashboard.ViewComponents.Models;
using HD.Station.Security;
using HD.Station.Security.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HD.Station.Dashboard.Mvc
{
    public class GeneralProgrammeViewComponent : ViewComponent
    {
       
        private IContentsManager _contentsManager;
        private IProgrammeManager _programme;

        public GeneralProgrammeViewComponent(
            IContentsManager contentsManager,
            IProgrammeManager programme
            )
        {
            _contentsManager = contentsManager;

            _programme = programme;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var programmeReport = new List<GeneralProgrammeModel>();
            var contents = (await _contentsManager.QueryAsync()).Select(m=> new {Programme=m.Programme,Name=m.Name }).GroupBy(m=>m.Programme).ToList();

            foreach(var item in contents)
            {
                var obj = new GeneralProgrammeModel
                {
                    Programme = item.Key.Name,
                    ContentsNumber = item.Count()
                };
                programmeReport.Add(obj);
            }
            return View(programmeReport);
        }
      

    }
}
