using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents
{
    public class UserLogFilter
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

    public enum HistoryAction
    {
        Download,
        Upload,
        Censor,
        CensorDepartment,
        Removed,
        BroadCast
    }
}
