using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Integration.Model
{
    public class HDContent : ContentBase
    {
        public override Guid Id { get; set; }
        public override string Code { get; set; }
        public long Duration { get; set; }
        public override string Name { get; set; }
        public override string Description { get; set; }
        public override DateTimeOffset? BroadcastDate { get; set; }
        public override DateTimeOffset CreatedDate { get; set; }
        public override string? CreatedUser { get; set; }
        public override Guid? ParentId { get; set; }
        public Guid? ProgrammeId { get; set; }
        public string? ProgrammeName { get; set; }
        public Guid? OUId { get; set; }
        public string? GroupName { get; set; }
        public int RunCount { get; set; }
        public override ApprovalStatus ApprovalStatus { get; set; }
    }
}
