using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.History.Models
{
    public class ContentRunLogIndexViewModel
    {
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? ToDate { get; set; }

    }
    public class ContentRunLogFilter
    {

        public List<Guid>? ProgrammeIds { get; set; }
        public List<Guid>? DepartmentIds { get; set; }
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? ToDate { get; set; }

    }

  
}
