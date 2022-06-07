using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentDeleteMultipleConfirmedViewModel {
        public Guid[] Ids { get; set; }
        public bool ForceDelete { get; set; }
        public Guid JobTemplateId { get; set; }
        public Priority Priority { get; set; }
        public string Description { get; set; }
    }
}
