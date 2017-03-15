using HD.Station.Areas.Systems.Models.AssetTypes;
using HD.Station.Areas.Contents.Models.Contents;
using HD.Station.Areas.Contents.Services;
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
using HD.Station.Areas.Systems;
using HD.Station.Data.MediaAssets;


namespace HD.Station.Areas.Contents.Controllers
{
    [Area("Contents")]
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
        //[AdminMenu(Name = "Content", Group = "Contents", DisplayOrder = 110)]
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
        public IActionResult Index([DataSourceRequest]DataSourceRequest request,
                        string nameSearch,
                        string descriptionSearch,
                        string programmeNameId,
                        string genreId, 
                        string subjectId, 
                        string targetAudienceId)
        {
            var query = Business.GetContentsJoin(HttpContext.User, false, nameSearch, descriptionSearch, programmeNameId, genreId, subjectId, targetAudienceId);

            //if (!string.IsNullOrWhiteSpace(filterText))
            //{
            //    query = query.Where(g => g.Name.Contains(filterText) || g.Description.Contains(filterText) || g.Code.Contains(filterText) || g.ProgrammeName.Contains(filterText));
            //}

            return Json(query.ToDataSourceResult(request));
        }

        [HttpGet("{id:guid}")]
        // GET: Content/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Details(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelProgramme =  Business.GetProgrammes();
            var modelGenre = Business.GetGenres();
            var modelSubject = Business.GetSubjects();
            var modelTargetAudience = Business.GetTargetAudiences();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new ContentsDetailsViewModel
                {
                    Content = ContentViewModel.FromModel(model,modelProgramme, modelGenre, modelSubject, modelTargetAudience)
                };

                return View(vm);
            }
            else
            {
                return Unauthorized();
            }
        }

        [HttpGet("{id:guid}/[action]")]
        // GET: Content/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        public async Task<IActionResult> Info(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelProgramme = Business.GetProgrammes();
            var modelGenre = Business.GetGenres();
            var modelSubject = Business.GetSubjects();
            var modelTargetAudience = Business.GetTargetAudiences();

            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, Permission.Access))
            {
                var vm = new ContentsDetailsViewModel
                {
                    Content = ContentViewModel.FromModel(model, modelProgramme, modelGenre, modelSubject, modelTargetAudience)
                };

                return PartialView(vm);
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
        [HttpGet("[action]")]
        public IActionResult GetGenres()
        {
            var query = Business.GetGenres();

            return Json(query.ToList());
        }

        [HttpGet("[action]")]
        public IActionResult GetSubjects()
        {
            var query = Business.GetSubjects();

            return Json(query.ToList());
        }
        [HttpGet("[action]")]
        public IActionResult GetTargetAudiences()
        {
            var query = Business.GetTargetAudiences();

            return Json(query.ToList());
        }
        // GET: Content/Create
        [HttpGet("[action]")]
        public IActionResult Create()
        {
            var modelProgramme = Business.GetProgrammes();
            var modelGenre = Business.GetGenres();
            var modelSubject = Business.GetSubjects();
            var modelTargetAudience = Business.GetTargetAudiences();
            var vm = new ContentsEditViewModel
            {
                Content = ContentViewModel.FromModel(null, modelProgramme, modelGenre, modelSubject, modelTargetAudience)
            };

            return View(vm);
        }

        // POST: Content/Create
        [HttpPost("[action]")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Description,ProgrammeId,Duration,Code,Status,Revision,Archived,Type,GenreIds,SubjectIds,TargetAudienceIds")] ContentViewModel content)
        {
            var contents = new Content()
            {

                Id = content.Id,
                Name = content.Name,
                Description = content.Description,
                ProgrammeId = content.ProgrammeId,
                Code = content.Code,
                Duration = content.Duration,
                Revision = content.Revision,
                Type = content.Type,
                Status = content.Status,
                Archived = content.Archived,
            };
            foreach (var genre_id in content.GenreIds)
            {
                contents.ContentGenre.Add(new ContentGenre()
                {
                    GenreId = genre_id
                });
            }
            foreach (var subject_id in content.SubjectIds)
            {
                contents.ContentSubject.Add(new ContentSubject()
                {
                    SubjectId = subject_id
                });
            }
            foreach (var targetaudience_id in content.TargetAudienceIds)
            {
                contents.ContentTargetAudience.Add(new ContentTargetAudience()
                {
                    TargetAudienceId = targetaudience_id
                });
            }
            if (ModelState.IsValid)
            {
                var result = await Business.AddAsync(HttpContext.User, contents);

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
                Content = content
            };

            return View(vm);
        }

        // GET: Content/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D/
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelProgramme = Business.GetProgrammes();
            var modelGenre = Business.GetGenres();
            var modelSubject = Business.GetSubjects();
            var modelTargetAudience = Business.GetTargetAudiences();
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Update))
            {
                var vm = new ContentsEditViewModel
                {
                    Content = ContentViewModel.FromModel(model,modelProgramme, modelGenre, modelSubject, modelTargetAudience)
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
        public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name,Description,ProgrammeId,Duration,Code,Status,Revision,Archived,Type,GenreIds,SubjectIds,TargetAudienceIds")] ContentViewModel content)
        {
            var content_genre_list = Business.GetContentGenrebyContentId(content.Id);
            var content_subject_list = Business.GetContentSubjectbyContentId(content.Id);
            var content_targetaudience_list = Business.GetContentTargetAudiencebyContentId(content.Id);
            try
            {
                foreach (var item in content_genre_list)
                {
                    Business.Db.Remove(item);
                }
                foreach (var item in content_subject_list)
                {
                    Business.Db.Remove(item);
                }
                foreach (var item in content_targetaudience_list)
                {
                    Business.Db.Remove(item);
                }
                //  Business.db.RemoveRange<ContentGenre>(content_genre_list);
            }
            catch (Exception ex)
            {

                throw;
            }
            var contents = new Content()
            {

                Id = content.Id,
                Name = content.Name,
                Description = content.Description,
                ProgrammeId = content.ProgrammeId,
                Code = content.Code,
                Duration = content.Duration,
                Revision = content.Revision,
                Type = content.Type,
                Status = content.Status,
                Archived = content.Archived,
            };

            foreach (var genre_id in content.GenreIds)
            {
                contents.ContentGenre.Add(new ContentGenre()
                {
                    GenreId = genre_id
                });
            }
            foreach (var subject_id in content.SubjectIds)
            {
                contents.ContentSubject.Add(new ContentSubject()
                {
                    SubjectId = subject_id
                });
            }
            foreach (var targetaudience_id in content.TargetAudienceIds)
            {
                contents.ContentTargetAudience.Add(new ContentTargetAudience()
                {
                    TargetAudienceId = targetaudience_id
                });
            }
            if (id != content.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await Business.UpdateAsync(HttpContext.User, contents);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index");
                }

                // TODO: map error to modal state
                ModelState.AddModelError(string.Empty, result.ToString());
            }

            var vm = new ContentsEditViewModel
            {
                Content = content
            };

            return View(vm);
        }

        [HttpGet("{id:guid}/[action]")]
        public IActionResult Approved()
        {
            
                return View();
            
        }

        [HttpGet("{id:guid}/[action]")]
        public IActionResult UploadFiles()
        {

            return View();

        }

        [HttpGet("{id:guid}/[action]")]
        public IActionResult Dowload()
        {

            return View();

        }

        // GET: Content/283FB2D5-6B32-4AEC-8D2B-2C9D72F17B3D
        [HttpGet("{id:guid}/[action]")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var model = await Business.GetByIdIncludeAsync(id);
            var modelProgramme = Business.GetProgrammes();
            var modelGenre = Business.GetGenres();
            var modelSubject = Business.GetSubjects();
            var modelTargetAudience = Business.GetTargetAudiences();
            if (model == null)
            {
                return NotFound();
            }

            if (await Authorizer.AuthorizeAsync(HttpContext.User, model, permission: Permission.Delete))
            {
                var vm = new ContentsDetailsViewModel
                {
                    Content = ContentViewModel.FromModel(model,modelProgramme, modelGenre, modelSubject, modelTargetAudience)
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