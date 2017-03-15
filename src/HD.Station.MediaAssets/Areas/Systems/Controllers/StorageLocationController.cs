using HD.Station.Areas.Systems.Models.StorageLocations;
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
    public class StorageLocationsController : Controller
    {
        public StorageLocationBusiness Business { get; set; }

        public ILogger Logger { get; set; }

        public IAuthorizationService Authorizer { get; set; }

        public StorageLocationsController(StorageLocationBusiness business, ILogger<StorageLocationsController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        // GET: StorageLocation
        [HttpGet]
        [AdminMenu(Name = "Storage Locations", Group = "Contents", DisplayOrder = 400)]
        public IActionResult Index(string filter, bool includeDisabled)
        {
            var vm = new StorageLocationsIndexViewModel
            {
                Filter = filter,
                IncludeDisabled = includeDisabled
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Index([DataSourceRequest]DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled)
        {
            var query = Business.GetStorageLocations(HttpContext.User, includeDisabled);

            if (!string.IsNullOrWhiteSpace(filterText))
            {
                query = query.Where(g => g.Name.Contains(filterText) || g.Description.Contains(filterText));
            }

            var result = query.ToDataSourceResult(request);
            return Json(result);
        }

        [HttpGet("{id:guid}")]
        // GET: StorageLocation/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await Business.GetByIdAsync(id);

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new StorageLocationsDetailsViewModel
                {
                    StorageLocation = StorageLocationViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // GET: StorageLocation/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var vm = new StorageLocationsEditViewModel
            {
                StorageLocation = new StorageLocationViewModel()
            };

            return View(vm);
        }

        // POST: StorageLocation/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Path,UncPath,StorageType,StorageTypeDescription")] StorageLocationViewModel StorageLocation)
        {
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(HttpContext.User, StorageLocation.ToModel());

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: populate the Business error to ModelState
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            // Re-prepare list item for list control
            var vm = new StorageLocationsEditViewModel
            {
                StorageLocation = StorageLocation
            };

            return View(vm);
        }

        // GET: StorageLocation/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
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
                var vm = new StorageLocationsEditViewModel
                {
                    StorageLocation = StorageLocationViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: StorageLocation/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Description,Path,UncPath,StorageType,StorageTypeDescription")] StorageLocationViewModel StorageLocation)
        {
            if (id != StorageLocation.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(HttpContext.User, StorageLocation.ToModel());
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new StorageLocationsEditViewModel
            {
                StorageLocation = StorageLocation
            };

            return View(vm);
        }

        // GET: StorageLocation/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Asset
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
                var vm = new StorageLocationsDetailsViewModel
                {
                    StorageLocation = StorageLocationViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: StorageLocation/Delete/5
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