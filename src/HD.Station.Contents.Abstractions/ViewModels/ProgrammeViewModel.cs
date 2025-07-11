using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HD.Data;

namespace HD.Station.Contents.Data {
    public partial class ProgrammeViewModel {
        public Guid Id { get; set; }
        [Required]
        public string Code { get; set; }
        [Required]
        public string Name { get; set; }
        public long? Duration { get; set; }
        public string? DurationStr {
            get {
                var tc = new TimeCode();
                tc.FromMiliSecond(Duration ?? 0);
                return tc.ToHDString();
            }
            set { }
        }
        public string? Description { get; set; }
        
        public string? Color { get; set; }
        public bool Disabled { get; set; }

        public Guid[]? WorkflowIds { get; set; }
        public Guid[]? ChannelIds { get; set; }
        public Guid[]? GenreIds { get; set; }
        public bool NowShowing { get; set; }
        public string? NowShowingName { get; set; }
        public Guid? ProgrammeGroupId { get; set; }

        public DateTimeOffset? StartDateTime { get; set; }
        public DateTimeOffset? EndDateTime { get;set; }
        public bool IsUseMultiPlatform { get; set; }
        public Guid? DefaultWorkflowId { get; set; }


    }
}
