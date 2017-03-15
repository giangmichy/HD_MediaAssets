using HD.Station.Areas.Systems.Models.TargetAudiences;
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
    public class TargetAudiencesController : Controller
    {
        public TargetAudienceBusiness Business { get; set; }

        public ILogger Logger { get; set; }

        public IAuthorizationService Authorizer { get; set; }

        public TargetAudiencesController(TargetAudienceBusiness business, ILogger<TargetAudiencesController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        // GET: TargetAudience
        [HttpGet]
        [AdminMenu(Name = "Target Audiences", Group = "Contents", DisplayOrder = 220)]
        public IActionResult Index(string filter, bool includeDisabled)
        {
            var vm = new TargetAudiencesIndexViewModel
            {
                Filter = filter,
                IncludeDisabled = includeDisabled
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Index([DataSourceRequest]DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled)
        {
            var query = Business.GetTargetAudiences(HttpContext.User, includeDisabled);

            if (!string.IsNullOrWhiteSpace(filterText))
            {
                query = query.Where(g => g.Name.Contains(filterText) || g.Description.Contains(filterText));
            }

            return Json(query.ToDataSourceResult(request));
        }

        [HttpGet("{id:guid}")]
        // GET: TargetAudience/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await Business.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new TargetAudiencesDetailsViewModel
                {
                    TargetAudience = TargetAudienceViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // GET: TargetAudience/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var vm = new TargetAudiencesEditViewModel
            {
                TargetAudience = new TargetAudienceViewModel()
            };

            return View(vm);
        }

        // POST: TargetAudience/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Disabled")] TargetAudienceViewModel TargetAudience)
        {
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(HttpContext.User, TargetAudience.ToModel());

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: populate the Business error to ModelState
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            // Re-prepare list item for list control
            var vm = new TargetAudiencesEditViewModel
            {
                TargetAudience = TargetAudience
            };

            return View(vm);
        }

        // GET: TargetAudience/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await Business.GetByIdAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Update))
            {
                var vm = new TargetAudiencesEditViewModel
                {
                    TargetAudience = TargetAudienceViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: TargetAudience/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Description,Disabled,Revision")] TargetAudienceViewModel TargetAudience)
        {
            if (id != TargetAudience.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(HttpContext.User, TargetAudience.ToModel());
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new TargetAudiencesEditViewModel
            {
                TargetAudience = TargetAudience
            };

            return View(vm);
        }

        // GET: TargetAudience/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Asset
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await Business.GetByIdAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Delete))
            {
                var vm = new TargetAudiencesDetailsViewModel
                {
                    TargetAudience = TargetAudienceViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: TargetAudience/Delete/5
        [ActionName("Delete")]
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var model = await Business.GetByIdAsync(id);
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