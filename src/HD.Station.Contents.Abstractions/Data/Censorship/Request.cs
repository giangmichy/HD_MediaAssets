using HD.Station.Contents.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HD.Station.Contents.Censorship
{
    [Table(nameof(Request), Schema = "Censorship")]
    public class Request
    {
        [Key]
        public Guid Id { get; set; }
        public string? Content { get; set; }
        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }
        public RequestState State { get; set; }
        public ApprovalStatus Status { get; set; }
        public Priority Priority { get; set; }
        public Guid ContentId { get; set; }
        [ForeignKey(nameof(ContentId))]
        public Content RequestedContent { get; set; }
        public Guid ApprovalTypeId { get; set; }
        [ForeignKey(nameof(ApprovalTypeId))]
        public ApprovalType ApprovalType { get; set; }
        public string? Data { get; set; }
        public string? RequestUser { get; set; }
        public Guid? AssetId { get; set; }
    }
}
