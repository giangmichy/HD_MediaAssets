using HD.Station.Areas.Systems.Models.AssetTypes;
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
    public class AssetTypesController : Controller
    {
        public AssetTypeBusiness Business { get; set; }

        public ILogger Logger { get; set; }

        public IAuthorizationService Authorizer { get; set; }

        public AssetTypesController(AssetTypeBusiness business, ILogger<AssetTypesController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        // GET: AssetType
        [HttpGet]
        [AdminMenu(Name = "Asset Types", Group = "Contents", DisplayOrder = 10)]
        public IActionResult Index(string filter, bool includeDisabled)
        {
            var vm = new AssetTypesIndexViewModel
            {
                Filter = filter,
                IncludeDisabled = includeDisabled
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Index([DataSourceRequest]DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled)
        {
            var query = Business.GetAssetTypesJoin(HttpContext.User, includeDisabled);

           /* if (!string.IsNullOrWhiteSpace(filterText))
            {
                query = query.Where(g => g.Name.Contains(filterText) || g.Description.Contains(filterText));
            }*/

            return Json(query.ToDataSourceResult(request));
        }

        [HttpGet("{id:guid}")]
        // GET: AssetType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelStorageLocation =  Business.GetStorageLocations();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new AssetTypesDetailsViewModel
                {
                    AssetType = AssetTypeViewModel.FromModel(model,modelStorageLocation)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }
        [HttpGet("[action]")]
        public IActionResult GetStorageLocations()
        {
            var query = Business.GetStorageLocations();
          
            return Json(query.ToList());
        }
        // GET: AssetType/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var modelStorageLocation = Business.GetStorageLocations();
            var vm = new AssetTypesEditViewModel
            {
                AssetType = AssetTypeViewModel.FromModel(null, modelStorageLocation)
            };

            return View(vm);
        }

        // POST: AssetType/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,StorageLocationId,DefaultPath")] AssetTypeViewModel AssetType)
        {
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(HttpContext.User, AssetType.ToModel());

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: populate the Business error to ModelState
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            // Re-prepare list item for list control
            var vm = new AssetTypesEditViewModel
            {
                AssetType = AssetType
            };

            return View(vm);
        }

        // GET: AssetType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelStorageLocation = Business.GetStorageLocations();
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Update))
            {
                var vm = new AssetTypesEditViewModel
                {
                    AssetType = AssetTypeViewModel.FromModel(model,modelStorageLocation)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: AssetType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Description,StorageLocationId,DefaultPath")] AssetTypeViewModel AssetType)
        {
            if (id != AssetType.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(HttpContext.User, AssetType.ToModel());
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new AssetTypesEditViewModel
            {
                AssetType = AssetType
            };

            return View(vm);
        }

        // GET: AssetType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Asset
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelStorageLocation = Business.GetStorageLocations();
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Delete))
            {
                var vm = new AssetTypesDetailsViewModel
                {
                    AssetType = AssetTypeViewModel.FromModel(model,modelStorageLocation)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: AssetType/Delete/5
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