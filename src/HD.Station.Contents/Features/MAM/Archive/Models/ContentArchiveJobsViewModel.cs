using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Jobs;

namespace HD.Station.Contents.Features.MAM.Models
{
    public class ContentArchiveJobsViewModel
    {
        public Guid TemplateId { get; set; }
        public string TemplateName { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string Parameters { get; set; }
        public Priority Priority { get; set; }
        public Guid[] Ids { get; set; }

        public IEnumerable<Content> Contents { get; set; }
        public IEnumerable<JobTemplate> Templates { get; set; }
        public IEnumerable<Guid> Allowed { get; set; }
        public string Message { get; set; }

        public string? SearchText { get; set; } // from AssetFilter
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public Guid[]? ProgrammeIds { get; set; }
        public Guid? ContentTypeId { get; set; }

        public ContentArchiveFilterProfile FilterProfile { get; set; }
    }
}
