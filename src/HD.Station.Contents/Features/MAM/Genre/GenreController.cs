using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.Station.Contents.Features.MAM.Shared;
using HD.Station.Contents.Data;
using HD.Station.Security;
using HD.Station.Contents.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace HD.Station.Contents.Features.MAM.Genres
{
    [Area("MAM")]
    public class GenreController : MAMController
    {
        private IGenreManager _manager;
        public GenreController(IGenreManager manager)
        {

            _manager = manager;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [Permission(nameof(Index))]
        public async Task<IActionResult> GetAllAsync([DataSourceRequest] DataSourceRequest request,
            string filterText = null, bool includeDisabled = false)
        {
            var data = await _manager.QueryAsync(filterText, includeDisabled);

            var dataSourceResult = await data.Include(g => g.Parent)
                .Select(g => new
                {
                    g.Id,
                    g.Name,
                    g.Description,
                    g.Note,
                    g.Duration,
                    g.Disabled,
                    g.ParentId,
                    ParentName = g.Parent != null ? g.Parent.Name : ""
                })
                .ToDataSourceResultAsync(request);

            return Json(dataSourceResult);
        }


        [HttpGet]
        [Permission(nameof(Index))]
        public async Task<IActionResult> GetParentsAsync([DataSourceRequest] DataSourceRequest request,
            [FromServices] ContentsDbContext dbContext)
        {
            var data = dbContext.Genres;

            var dataSourceResult = await data
                .Where(g => !g.ParentId.HasValue)
                .Select(g => new
                {
                    g.Id,
                    g.Name,
                    g.Disabled
                })
                .ToDataSourceResultAsync(request);

            return Json(dataSourceResult.Data);
        }


        [HttpGet]
        [Permission(nameof(Operations.Create))]
        public async Task<IActionResult> CreateAsync([FromServices] ContentsDbContext dbContext)
        {
            var editModel = new GenreEditModel
            {
                ParentOptions = (await dbContext.Genres.Where(g => !g.ParentId.HasValue)
                        .Select(g => new SelectListItem
                        {
                            Value = g.Id.ToString(),
                            Text = g.Name
                        }).OrderBy(g => g.Text).ToListAsync())
            };
            return View(editModel);
        }

        [HttpPost]
        [Permission(nameof(Operations.Create))]
        public async Task<IActionResult> CreateAsync(Genre viewModel)
        {
            if (ModelState.IsValid)
            {

                try
                {
                    var result = (await _manager.AddAsync(viewModel)).State;

                    return JsonResponse(result, ActionType.Create, viewModel.Id);
                }
                catch (Exception ex)
                {

                    return Json(new JsonResponse("ERROR", ex.Message));
                }
            }
            else
            {
                return Json(ModelState);
            }
        }

        [HttpGet]
        [Permission(nameof(Operations.Create))]
        public async Task<IActionResult> CreateRangeAsync([FromServices] ContentsDbContext dbContext)
        {
            var editModel = new GenreEditModel
            {
                ParentOptions = (await dbContext.Genres.Where(g => !g.ParentId.HasValue)
                        .Select(g => new SelectListItem
                        {
                            Value = g.Id.ToString(),
                            Text = g.Name
                        }).OrderBy(g => g.Text).ToListAsync())
            };
            return View(editModel);
        }

        [HttpPost]
        [Permission(nameof(Operations.Create))]
        public async Task<IActionResult> CreateRangeAsync(Genre viewModel)
        {
            if (ModelState.IsValid)
            {

                try
                {
                    var result = OperationResult.Success;
                    var names = viewModel.Name.Split(';');
                    if (names.Count() > 0)
                    {
                        foreach(var name in names)
                        {
                            var genreNew = new Genre {
                                Id = Guid.Empty,
                                Name = name,
                                Description = viewModel.Description,
                                Note = viewModel.Note,
                                ParentId = viewModel.ParentId,
                                Disabled = viewModel.Disabled,
                                Duration = viewModel.Duration
                            };
                            await _manager.AddAsync(genreNew);
                        }
                        
                    }
                    return JsonResponse(result, ActionType.Create, viewModel.Id);
                }
                catch (Exception ex)
                {
                    return Json(new JsonResponse("ERROR", ex.Message));
                }
            }
            else
            {
                return Json(ModelState);
            }
        }

        [HttpGet]
        [Permission(nameof(Operations.Delete))]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var assetType = (await _manager.GetByIdAsync(id)).EditItem;
                var viewModel = new DeleteViewModel
                {
                    Id = assetType.Id,
                    Name = assetType.Name,
                    Description = assetType.Description
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Permission(nameof(Operations.Delete))]
        public async Task<IActionResult> DeleteAsync(DeleteViewModel viewModel)
        {
            try
            {
                //var assetType = await _manager.GetAsync(viewModel.Id);
                var result = await _manager.DeleteByIdAsync(viewModel.Id);

                return JsonResponse(result, ActionType.Delete);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission(nameof(Operations.Update))]
        public async Task<IActionResult> EditAsync(Guid id, [FromServices] ContentsDbContext dbContext)
        {
            try
            {
                var (state, genre) = await _manager.GetByIdAsync(id);

                if (genre == null)
                {
                    return NotFound();
                }

                var editModel = new GenreEditModel
                {
                    Id = genre.Id,
                    Description = genre.Description,
                    Name = genre.Name,
                    Note = genre.Note,
                    Disabled = genre.Disabled,
                    ParentId = genre.ParentId,
                    Duration = genre.Duration,
                    HasChild = await dbContext.Genres.AnyAsync(g => g.ParentId == id),
                    ParentOptions = await dbContext.Genres.Where(g => !g.ParentId.HasValue && g.Id != id)
                        .Select(g => new SelectListItem
                        {
                            Value = g.Id.ToString(),
                            Text = g.Name
                        }).OrderBy(g => g.Text).ToListAsync()
                };
                return View(editModel);
            }
            catch (Exception)
            {

                throw;
            }
        }
        [HttpPost]
        [Permission(nameof(Operations.Update))]
        public async Task<IActionResult> EditAsync(Genre viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _manager.UpdateAsync(viewModel);
                    return JsonResponse(result, ActionType.Edit, viewModel.Id);
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return JsonResponse(StatusType.ERROR, ModelState);
            }
        }
    }
}
