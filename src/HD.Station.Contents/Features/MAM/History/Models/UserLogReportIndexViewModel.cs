using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Features.MAM.History.Models
{
    public class UserLogReportIndexViewModel
    {
        public List<string>? Users { get; set; }
        public List<Guid>? ChannelIds { get; set; }
        public List<Guid>? ProgrammeIds { get; set; }
        public List<Guid>? ProgrammeGroupIds { get; set; }
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? ToDate { get; set; }
        public HistoryAction Action { get; set; }
        public bool? Copyright { get; set; }
    }
}
