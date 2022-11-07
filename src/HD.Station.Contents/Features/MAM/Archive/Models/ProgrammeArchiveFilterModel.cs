using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Features.MAM.Models
{
    public class ProgrammeArchiveFilterModel
    {
        public string? SearchText { get; set; } // from AssetFilter
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
        public Guid[]? ProgrammeIds { get; set; }
        public Guid? ChannelId { get; set; }
        public Guid? ContentTypeId { get; set; }
        public Guid? ProgrammeGroupId { get; set; }

        public Guid Id { get; set; }

    }
}
