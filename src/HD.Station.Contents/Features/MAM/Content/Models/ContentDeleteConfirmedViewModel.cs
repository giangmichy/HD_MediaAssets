using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Features.MAM.Contents.Models
{
    public class ContentDeleteConfirmedViewModel
    {
        public Guid Id { get; set; }
        public bool ForceDelete { get; set; }
        public Guid JobTemplateId { get; set; }
        public Priority Priority { get; set; }
        public string Description { get; set; }
    }
}
