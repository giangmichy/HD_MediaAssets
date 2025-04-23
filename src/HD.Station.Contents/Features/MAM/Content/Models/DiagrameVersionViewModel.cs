using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Models
{
    public class DiagrameVersionViewModel
    {
        public Guid Id { get; set; }
        public Guid WorkflowDiagramId { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public string CreatedDateString => CreatedDate != null ? TimeHelper.ToStringBySystemTimeZoneId(CreatedDate, null, "yyyy-MM-dd HH:mm:ss") : "";
        public string CreatedUser { get; set; }
        public string Description { get; set; }
        public bool Activated { get; set; }
    }
}
