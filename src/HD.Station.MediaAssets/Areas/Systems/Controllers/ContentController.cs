using HD.Station.Areas.Systems.Models.AssetTypes;
using HD.Station.Areas.Systems.Models.Contents;
using HD.Station.Areas.Systems.Services;
using HD.Station.Security;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Controllers
{
    [Area("Systems")]
    [Route("[area]/[controller]")]
    public class ContentsController : Controller
    {
        public ContentBusiness Business { get; set; }

        public ILogger Logger { get; set; }

        public IAuthorizationService Authorizer { get; set; }

        public ContentsController(ContentBusiness business, ILogger<ContentsController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        // GET: Content
        [HttpGet]
        [AdminMenu(Name = "Content", Group = "Contents", DisplayOrder = 110)]
        public IActionResult Index(string filter, bool includeArchived)
        {
            var vm = new ContentsIndexViewModel
            {
                Filter = filter,
                IncludeArchived = includeArchived
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Index([DataSourceRequest]DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeArchived)
        {
            var query = Business.GetContentsJoin(HttpContext.User, includeArchived);

            //if (!string.IsNullOrWhiteSpace(filterText))
            //{
            //    query = query.Where(g => g.Name.Contains(filterText) || g.Description.Contains(filterText));
            //}

            return Json(query.ToDataSourceResult(request));
        }

        [HttpGet("{id:guid}")]
        // GET: Content/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelProgramme =  Business.GetProgrammes();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new ContentsDetailsViewModel
                {
                    Content = ContentViewModel.FromModel(model,modelProgramme)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }
        [HttpGet("[action]")]
        public IActionResult GetProgrammes()
        {
            var query = Business.GetProgrammes();
          
            return Json(query.ToList());
        }
        // GET: Content/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var modelProgramme = Business.GetProgrammes();
            var vm = new ContentsEditViewModel
            {
                Content = ContentViewModel.FromModel(null, modelProgramme)
            };

            return View(vm);
        }

        // POST: Content/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,ProgrammeId,Duration,Code,Status,Revision,Archived,YoutubeLink,Type")] ContentViewModel Content)
        {
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(HttpContext.User, Content.ToModel());

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: populate the Business error to ModelState
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            // Re-prepare list item for list control
            var vm = new ContentsEditViewModel
            {
                Content = Content
            };

            return View(vm);
        }

        // GET: Content/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelProgramme = Business.GetProgrammes();
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Update))
            {
                var vm = new ContentsEditViewModel
                {
                    Content = ContentViewModel.FromModel(model,modelProgramme)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: Content/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Description,ProgrammeId,Duration,Code,Status,Revision,Archived,YoutubeLink,Type")] ContentViewModel Content)
        {
            if (id != Content.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(HttpContext.User, Content.ToModel());
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new ContentsEditViewModel
            {
                Content = Content
            };

            return View(vm);
        }

        // GET: Content/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelProgramme = Business.GetProgrammes();
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Delete))
            {
                var vm = new ContentsDetailsViewModel
                {
                    Content = ContentViewModel.FromModel(model,modelProgramme)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: Content/Delete/5
        [ActionName("Delete")]
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var result = await Business.DeleteIdAsync(HttpContext.User, model);
            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }

            // TODO: map error to modal state
            ModelState.AddModelError(string.Empty, result.ToString());

            return await Delete(id);
        }
    }
}