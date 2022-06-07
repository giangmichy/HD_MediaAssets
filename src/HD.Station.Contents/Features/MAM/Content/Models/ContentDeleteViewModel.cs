using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Contents.Data;
using HD.Station.Jobs;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentDeleteViewModel {
        public Content Content { get; set; }
        public string Message { get; set; }
        public bool DeleteAllowed { get; set; }
        public bool ForceDeleteAllowed { get; set; }
        public string ForceDeleteMessage { get; set; }
        public IEnumerable<JobTemplate> Templates { get; set; }
    }
}
