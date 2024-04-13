using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.Jobs;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentDeleteMultipleViewModel
    {
        public IEnumerable<Content> Contents { get; set; }
        public IEnumerable<Guid> Allowed { get; set; }
        public IEnumerable<Guid> AdminAllowed { get; set; }
        public bool ForceDeleteAllowed { get; set; }
        public string ForceDeleteMessage { get; set; }
        public IEnumerable<JobTemplate> Templates { get; set; }
        public bool? IsKplusView { get; set; }
    }
}
