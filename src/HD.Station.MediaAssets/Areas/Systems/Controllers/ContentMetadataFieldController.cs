using HD.Station.Areas.Systems.Models.ContentMetadataFields;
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
    public class ContentMetadataFieldsController : Controller
    {
        public ContentMetadataFieldBusiness Business { get; set; }

        public ILogger Logger { get; set; }

        public IAuthorizationService Authorizer { get; set; }

        public ContentMetadataFieldsController(ContentMetadataFieldBusiness business, ILogger<ContentMetadataFieldsController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        // GET: Metadata

        [HttpGet]
        [AdminMenu(Name = "Metadata Field", Group = "Metadata", DisplayOrder = 110)]
        public IActionResult Index(string filter, bool includeDisabled = false)
        {
            var vm = new ContentMetadataFieldsIndexViewModel
            {
                Filter = filter,
                IncludeDisabled = includeDisabled,
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Index([DataSourceRequest]DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled)
        {
            var query = Business.GetContentMetadataFieldsJoin(HttpContext.User, includeDisabled);


            if (!string.IsNullOrWhiteSpace(filterText))
            {
                query = query.Where(g => g.Name.Contains(filterText) || g.Description.Contains(filterText) || g.FieldTypeName.Contains(filterText) );
            }

            return Json(query.ToDataSourceResult(request));
        }

        [HttpGet("{id:guid}")]
        // GET: MetadataField/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelContentMetadataType = Business.GetContentMetadataTypes();
            var modelContentMetadataFieldType = Business.GetContentMetadataFieldTypes();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new ContentMetadataFieldsDetailsViewModel
                {
                    ContentMetadataField = ContentMetadataFieldViewModel.FromModel(model,  modelContentMetadataFieldType, modelContentMetadataType)
                };

                return View(vm);
            }

            else
            {
                return Unauthorized();
            }
        }
      

        [HttpGet("[action]")]
        public IActionResult GetContentMetadataFieldTypes()
        {
            var query = Business.GetContentMetadataFieldTypes();

            return Json(query.ToList());
        }

        // GET: Metadata/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var modelContentMetadataType = Business.GetContentMetadataTypes();
            var modelContentMetadataFieldType = Business.GetContentMetadataFieldTypes();

            var vm = new ContentMetadataFieldsEditViewModel
            {
                ContentMetadataField = ContentMetadataFieldViewModel.FromModel(null,  modelContentMetadataFieldType, modelContentMetadataType)
            };

            return View(vm);
        }

        // POST: Metadata/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,Label,Disabled,Mask,Pattern,DefaultValue,ValueOptionSql,ContentMetadataTypeId,ContentMetadataFieldTypeId")] ContentMetadataFieldViewModel ContentMetadataField)
        {
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(HttpContext.User, ContentMetadataField.ToModel());

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: populate the Business error to ModelState
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            // Re-prepare list item for list control
            var vm = new ContentMetadataFieldsEditViewModel
            {
                ContentMetadataField = ContentMetadataField
            };

            return View(vm);
        }

        // GET: Metadata/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelContentMetadataType = Business.GetContentMetadataTypes();
            var modelContentMetadataFieldType = Business.GetContentMetadataFieldTypes();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Update))
            {
                var vm = new ContentMetadataFieldsEditViewModel
                {
                    ContentMetadataField = ContentMetadataFieldViewModel.FromModel(model,  modelContentMetadataFieldType, modelContentMetadataType)
                };

                return View(vm);
            }

            else
            {
                return Unauthorized();
            }
        }

        // POST: Metadata/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Description,Label,Disabled,Mask,Pattern,DefaultValue,ValueOptionSql,ContentMetadataTypeId,ContentMetadataFieldTypeId")] ContentMetadataFieldViewModel ContentMetadataField)
        {
            if (id != ContentMetadataField.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(HttpContext.User, ContentMetadataField.ToModel());
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new ContentMetadataFieldsEditViewModel
            {
                ContentMetadataField = ContentMetadataField
            };

            return View(vm);
        }

        // GET: Metadata/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelContentMetadataType = Business.GetContentMetadataTypes();
            var modelContentMetadataFieldType = Business.GetContentMetadataFieldTypes();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Delete))
            {
                var vm = new ContentMetadataFieldsDetailsViewModel
                {
                    ContentMetadataField = ContentMetadataFieldViewModel.FromModel(model, modelContentMetadataFieldType, modelContentMetadataType)
                };

                return View(vm);
            }

            else
            {
                return Unauthorized();
            }
        }

        // POST: Metadata/Delete/5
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

        

        // POST: Metadata/Create
        //[HttpPost("[action]")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Value([Bind("ContentMetadataFieldId,Value")] ContentMetadataValueViewModel ContentMetadataValue)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var result = await Business.AddAsync(HttpContext.User, ContentMetadataValue.ToModel());

        //        if (result.Succeeded)
        //        {
        //            return RedirectToAction("Index");
        //        }

        //        // TODO: populate the Business error to ModelState
        //        ModelState.AddModelError(string.Empty, result.ToString());
        //    }

        //    // Re-prepare list item for list control
        //    var vm = new ContentMetadataValueEditsViewModel
        //    {
        //        ContentMetadataValue = ContentMetadataValue
        //    };

        //    return View(vm);
        //}
    }
}