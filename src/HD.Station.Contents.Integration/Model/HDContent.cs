using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Integration.Model
{
    public class HDContent : IContent
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public long Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTimeOffset? BroadcastDate { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public string? CreatedUser { get; set; }
        public Guid? ParentId { get; set; }
        public Guid? ProgrammeId { get; set; }
        public Guid? ProgrameName { get; set; }
        public int RunCount { get; set; }
    }
}
