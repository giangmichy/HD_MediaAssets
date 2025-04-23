using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HD.Station.Contents.Models
{
    public class WorkflowChangeViewModel
    {
        public IEnumerable<SelectListItem> Channels {  get; set; }
        public IEnumerable<SelectListItem> ProgrammeGroups { get; set; }
        public IEnumerable<SelectListItem> Programmes { get; set; }
        public IEnumerable<SelectListItem> Workflows { get; set; }
        public IEnumerable<SelectListItem> DiagramVersions { get; set; }
        public Guid? DiagramVersionId { get; set; }
    }
}
