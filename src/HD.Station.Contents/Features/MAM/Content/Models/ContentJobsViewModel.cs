using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.Jobs;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentJobsViewModel
    {
        public IEnumerable<Content> Contents { get; set; }
        public IEnumerable<Guid> Allowed { get; set; }
        public string Message { get; set; }
        public string Name { get; set; }
        public Guid TemplateId { get; set; }
        public Priority Priority { get; set; }
        public string Description { get; set; }
        public Guid[] Ids { get; set; }
    }
}
