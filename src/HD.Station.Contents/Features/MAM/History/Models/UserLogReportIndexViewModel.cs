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

        public UserLogReportIndexViewModelFilter ToModel()
        {
            return new UserLogReportIndexViewModelFilter
            {
                Users = Users,
                ChannelIds = ChannelIds,
                ProgrammeIds = ProgrammeIds,
                ProgrammeGroupIds = ProgrammeGroupIds,
                FromDate = FromDate?.ToString("yyyy-MM-ddTHH:mm:ss"),
                ToDate = ToDate?.ToString("yyyy-MM-ddTHH:mm:ss"),
                Action = Action,
                Copyright = Copyright == null ? null : Copyright.HasValue && Copyright.Value ? "true" : "false",
            };
        }
    }

    public class UserLogReportIndexViewModelFilter
    {
        public List<string>? Users { get; set; }
        public List<Guid>? ChannelIds { get; set; }
        public List<Guid>? ProgrammeIds { get; set; }
        public List<Guid>? ProgrammeGroupIds { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
        public HistoryAction Action { get; set; }
        public string? Copyright { get; set; }
    }
}
