using HD.Station.Areas.Systems.Models.ContentMetadataProfileFields;
using HD.Station.Areas.Systems.Models.ContentMetadataProfiles;
using HD.Station.Areas.Systems.Services;
using HD.Station.Security;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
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
    public class ContentMetadataProfileFieldsController : Controller
    {
        public ContentMetadataProfileFieldBusiness Business { get; set; }

        public ILogger Logger { get; set; }

        public IAuthorizationService Authorizer { get; set; }

        public ContentMetadataProfileFieldsController(ContentMetadataProfileFieldBusiness business, ILogger<ContentMetadataProfileFieldsController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        // GET: AssetType
        [HttpGet]
        [AdminMenu(Name = "Profile Field", Group = "Contents", DisplayOrder = 10)]
        public IActionResult Index(string filter, bool includeDisabled)
        {
            var vm = new ContentMetadataProfileFieldsIndexViewModel
            {
                Filter = filter,
                IncludeDisabled = includeDisabled
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Index([DataSourceRequest]DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled)
        {
            var query = Business.GetContentMetadataProfileFieldsJoin(HttpContext.User, includeDisabled);

            if (!string.IsNullOrWhiteSpace(filterText))
            {
                query = query.Where(g => g.ProfileName.Contains(filterText) || g.FieldName.Contains(filterText));
            }

            return Json(query.ToDataSourceResult(request));
        }

        [HttpGet("{id:guid}")]
        // GET: AssetType/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelContentMetadataProfile = Business.GetContentMetadataProfiles();
            var modelContentMetadataField = Business.GetContentMetadataFields();


            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new ContentMetadataProfileFieldsDetailsViewModel
                {
                    ContentMetadataProfileField = ContentMetadataProfileFieldViewModel.FromModel(model, modelContentMetadataProfile, modelContentMetadataField)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }
        [HttpGet("[action]")]
        public IActionResult GetContentMetadataProfiles()
        {
            var query = Business.GetContentMetadataProfiles();

            return Json(query.ToList());
        }
        // GET: Ae/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var modelContentMetadataProfile = Business.GetContentMetadataProfiles();
            var modelContentMetadataField = Business.GetContentMetadataFields();

            var vm = new ContentMetadataProfileFieldsEditViewModel
            {
                ContentMetadataProfileField = ContentMetadataProfileFieldViewModel.FromModel(null, modelContentMetadataProfile, modelContentMetadataField)
            };

            return View(vm);
        }

        // POST: Ase/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ContentMetadataProfileId,ContentMetadataFieldId,OrderNumber,Visible,Enable,Searchable,Sortable")] ContentMetadataProfileFieldViewModel ContentMetadataProfileField)
        {
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(HttpContext.User, ContentMetadataProfileField.ToModel());

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: populate the Business error to ModelState
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            // Re-prepare list item for list control
            var vm = new ContentMetadataProfileFieldsEditViewModel
            {
                ContentMetadataProfileField = ContentMetadataProfileField
            };

            return View(vm);
        }

        // GET: Ae/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelContentMetadataProfile = Business.GetContentMetadataProfiles();
            var modelContentMetadataField = Business.GetContentMetadataFields();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Update))
            {
                var vm = new ContentMetadataProfileFieldsEditViewModel
                {
                    ContentMetadataProfileField = ContentMetadataProfileFieldViewModel.FromModel(model, modelContentMetadataProfile, modelContentMetadataField)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: Ae/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,ContentMetadataProfileId,ContentMetadataFieldId,OrderNumber,Visible,Enable,Searchable,Sortable")] ContentMetadataProfileFieldViewModel ContentMetadataProfileField)
        {
            if (id != ContentMetadataProfileField.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(HttpContext.User, ContentMetadataProfileField.ToModel());
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new ContentMetadataProfileFieldsEditViewModel
            {
                ContentMetadataProfileField = ContentMetadataProfileField
            };

            return View(vm);
        }

        // GET: Ae/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelContentMetadataProfile = Business.GetContentMetadataProfiles();
            var modelContentMetadataField = Business.GetContentMetadataFields();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Delete))
            {
                var vm = new ContentMetadataProfileFieldsDetailsViewModel
                {
                    ContentMetadataProfileField = ContentMetadataProfileFieldViewModel.FromModel(model, modelContentMetadataProfile, modelContentMetadataField)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: Ae/Delete/5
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