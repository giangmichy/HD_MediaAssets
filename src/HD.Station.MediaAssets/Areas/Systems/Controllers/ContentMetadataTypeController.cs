using HD.Station.Areas.Systems.Models.AssetTypes;
using HD.Station.Areas.Systems.Models.ContentMetadataTypes;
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
    public class ContentMetadataTypesController : Controller
    {
        public ContentMetadataTypeBusiness Business { get; set; }

        public ILogger Logger { get; set; }

        public IAuthorizationService Authorizer { get; set; }

        public ContentMetadataTypesController(ContentMetadataTypeBusiness business, ILogger<ContentMetadataTypesController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        // GET: MetadataType
        [HttpGet]
        [AdminMenu(Name = "Metadata Type", Group = "Metadata", DisplayOrder = 110)]
        public IActionResult Index(string filter, bool includeDisabled)
        {
            var vm = new ContentMetadataTypesIndexViewModel
            {
                Filter = filter,
                IncludeDisabled = includeDisabled
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Index([DataSourceRequest]DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled)
        {
            var query = Business.GetContentMetadataTypes(HttpContext.User, includeDisabled);

            if (!string.IsNullOrWhiteSpace(filterText))
            {
                query = query.Where(g => g.Name.Contains(filterText) || g.Description.Contains(filterText));
            }

            return Json(query.ToDataSourceResult(request));
        }

        [HttpGet("{id:guid}")]
        // GET: MetadataType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await Business.GetByIdAsync(id);
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new ContentMetadataTypesDetailsViewModel
                {
                    ContentMetadataType = ContentMetadataTypeViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }
        // GET: MetadataType/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var vm = new ContentMetadataTypesEditViewModel
            {
                ContentMetadataType = new ContentMetadataTypeViewModel()
            };

            return View(vm);
        }

        // POST: MetadataType/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description")] ContentMetadataTypeViewModel ContentMetadataType)
        {
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(HttpContext.User, ContentMetadataType.ToModel());

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: populate the Business error to ModelState
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            // Re-prepare list item for list control
            var vm = new ContentMetadataTypesEditViewModel
            {
                ContentMetadataType = ContentMetadataType
            };

            return View(vm);
        }

        // GET: MetadataType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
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
                var vm = new ContentMetadataTypesEditViewModel
                {
                    ContentMetadataType = ContentMetadataTypeViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: MetadataType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Description")] ContentMetadataTypeViewModel ContentMetadataType)
        {
            if (id != ContentMetadataType.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(HttpContext.User, ContentMetadataType.ToModel());
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new ContentMetadataTypesEditViewModel
            {
                ContentMetadataType = ContentMetadataType
            };

            return View(vm);
        }

        // GET: MetadataType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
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
                var vm = new ContentMetadataTypesDetailsViewModel
                {
                    ContentMetadataType = ContentMetadataTypeViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: MetadataType/Delete/5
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