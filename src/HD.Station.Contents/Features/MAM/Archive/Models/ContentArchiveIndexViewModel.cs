using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Jobs;

namespace HD.Station.Contents.Features.MAM.Models
{
    public class ContentArchiveIndexViewModel
    { 
        public List<JobTemplate> ContentArchiveTemplates { get; set; }
        public List<JobTemplate> ProgrammeArchiveTemplates { get; set; }
    }
}
