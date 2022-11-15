using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Censorship
{
    [Table(nameof(ApprovalState), Schema = "Censorship")]
    public class ApprovalState
    {
        [Key]
        public Guid Id { get; set; }

        public Guid RequestId { get; set; }
        [ForeignKey(nameof(RequestId))]
        public virtual Request Request { get; set; }

        public Guid ApprovalLevelId { get; set; }
        [ForeignKey(nameof(ApprovalLevelId))]
        public virtual ApprovalLevel ApprovalLevel { get; set; }

        public ApprovalStatus State { get; set; }
        public string? Approver { get; set; }
        public DateTimeOffset ApprovalDate { get; set; }
        public string? Reason { get; set; }
        public DateTimeOffset RequestedDate { get; set; }

        public Guid? ContentId { get; set; }
        [ForeignKey(nameof(ContentId))]
        public virtual Content Content { get; set; }
    }
}
