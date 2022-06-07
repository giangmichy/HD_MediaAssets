using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Censorship;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.Demo.Features
{
    [Route("demo/content")]
    public class ContentDemoController : Controller {
        IContentsManager _contentsManager;
        IContentStore _contentStore;
        public ContentDemoController(IContentsManager contentsManager, IContentStore contentStore) {
            _contentsManager = contentsManager;
            _contentStore = contentStore;
        }

        public async Task<IActionResult> IndexAsync(Guid? programId, Guid? subjectId, string keyword) {
            var contents = _contentStore.FilterByApproval(_contentStore.Query(), new Guid[] { Guid.Parse("76CBAB07-D7CD-E711-8460-00155D0A2E00"), Guid.Parse("7D17F5AB-7843-E811-846D-00155D0A2E00") }, new ApprovalStatus[] { ApprovalStatus.Pending, ApprovalStatus.Accepted });
            var contentIds = new Guid[] { Guid.Parse("d6ebb250-7697-42b9-8641-00042d34b779"), Guid.Parse("36ad0ab3-dbf6-4bf0-b34e-00045c9dedc3") };
            
            contents = contents.Distinct()
                //.Include(c => c.ContentSubjects).ThenInclude(cs => cs.Subject).Where(c => c.ContentSubjects.Any())
                .Where(c=> c.Programme.Code.Contains("BTTS"))
                .Where(c=> keyword==null || c.Name.Contains(keyword))
                //.Where(c => !subjectId.HasValue || c.ContentSubjects.Any(cs => cs.SubjectId == subjectId))
                .Where(c => !contentIds.Contains(c.Id))
                .Where(c=> !programId.HasValue || c.ProgrammeId== programId)
                .Take(20);
            var rs = contents
                //.Select(c => new ContentView {
                //    Id = c.Id,
                //    ModifiedUser = c.ModifiedUser,
                //    Name = c.Name,
                //    Programme = c.Programme,
                //    ProgrammeId = c.ProgrammeId,
                //    Status = c.Status,
                //    Duration = c.Duration,
                //    Description = c.Description,
                //    CreatedUser = c.CreatedUser,
                //    ContentSubjects = c.ContentSubjects,
                //    Subjects = c.ContentSubjects.Select(cs => cs.Subject),
                //    Code = c.Code
                //})
                .ToList();
            return Json(rs);
            return Json(contents.ToList());
        }

    }
    public class ContentView:Content {
        public IEnumerable<Subject> Subjects { get; set; }
    }

}
