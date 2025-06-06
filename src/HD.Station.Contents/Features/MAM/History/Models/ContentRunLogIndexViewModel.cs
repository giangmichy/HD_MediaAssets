using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Security.Data;

namespace HD.Station.Contents.Features.MAM.History.Models
{
    public class ContentRunLogIndexViewModel
    {
        public List<Guid>? ProgrammeIds { get; set; }
        public List<Guid>? ProgrammeGroupIds { get; set; }
        public List<Guid>? DepartmentIds { get; set; }
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? ToDate { get; set; }

        public ContentRunLogReportIndexViewModelFilter ToModel()
        {
            return new ContentRunLogReportIndexViewModelFilter
            {
                ProgrammeIds = ProgrammeIds,
                ProgrammeGroupIds = ProgrammeGroupIds,
                DepartmentIds = DepartmentIds,
                FromDate = FromDate?.ToString("yyyy-MM-ddTHH:mm:ss"),
                ToDate = ToDate?.ToString("yyyy-MM-ddTHH:mm:ss"),
            };
        }

    }

    public class ContentRunLogReportIndexViewModelFilter
    {
        public List<Guid>? ProgrammeIds { get; set; }
        public List<Guid>? ProgrammeGroupIds { get; set; }
        public List<Guid>? DepartmentIds { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
    }

}
