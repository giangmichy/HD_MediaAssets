using HD.Station.Areas.Systems.Models.Genres;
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
using System.Threading;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Controllers
{
    [Area("Systems")]
    [Route("[area]/[controller]")]
    public class GenresController : Controller
    {
        public GenreBusiness Business { get; set; }
        public ILogger Logger { get; set; }
        public IAuthorizationService Authorizer { get; set; }

        public GenresController(GenreBusiness business, ILogger<GenresController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        // GET: Genre
        [HttpGet]
        [AdminMenu(Name = "Genres", Group = "Contents", DisplayOrder = 200)]
        public IActionResult Index(string filter, bool includeDisabled)
        {
            var vm = new GenresIndexViewModel
            {
                Filter = filter,
                IncludeDisabled = includeDisabled
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Index([DataSourceRequest]DataSourceRequest request, [FromForm] string filterText, [FromForm] bool includeDisabled)
        {
            var query = Business.GetGenres(HttpContext.User, includeDisabled);

            if (!string.IsNullOrWhiteSpace(filterText))
            {
                query = query.Where(g => g.Name.Contains(filterText) || g.Description.Contains(filterText));
            }

            return Json(query.ToDataSourceResult(request));
        }

        [HttpGet("{id:guid}")]
        // GET: Genre/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> DetailsAsync(Guid id, CancellationToken cancellationToken)
        {
            var model = await Business.GetByIdAsync(id, cancellationToken);

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new GenresDetailsViewModel
                {
                    Genre = GenreViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // GET: Genre/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var vm = new GenresEditViewModel
            {
                Genre = new GenreViewModel()
            };

            return View(vm);
        }

        // POST: Genre/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateAsync([Bind("Name,Description,Disabled")] GenreViewModel genre, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(User, genre.ToModel(), cancellationToken);

                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: populate the Business error to ModelState
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            // Re-prepare list item for list control
            var vm = new GenresEditViewModel
            {
                Genre = genre
            };

            return View(vm);
        }

        // GET: Genre/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> EditAsync(Guid id, CancellationToken cancellationToken)
        {
            var model = await Business.GetByIdAsync(id, cancellationToken);
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Update))
            {
                var vm = new GenresEditViewModel
                {
                    Genre = GenreViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: Genre/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Edit
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAsync(Guid id, [Bind("Id,Name,Description,Disabled,Revision")] GenreViewModel genre, CancellationToken cancellationToken)
        {
            if (id != genre.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(User, genre.ToModel(), cancellationToken);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new GenresEditViewModel
            {
                Genre = genre
            };

            return View(vm);
        }

        // GET: Genre/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/Asset
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var model = await Business.GetByIdAsync(id, cancellationToken);
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Delete))
            {
                var vm = new GenresDetailsViewModel
                {
                    Genre = GenreViewModel.FromModel(model)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        // POST: Genre/Delete/5
        [ActionName("Delete")]
        [HttpPost("{id:guid}/[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmedAsync(Guid id, CancellationToken cancellationToken)
        {
            var model = await Business.GetByIdAsync(id, cancellationToken);
            var result = await Business.DeleteIdAsync(User, model, cancellationToken);
            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }

            // TODO: map error to modal state
            ModelState.AddModelError(string.Empty, result.ToString());

            return await DeleteAsync(id, cancellationToken);
        }
    }
}