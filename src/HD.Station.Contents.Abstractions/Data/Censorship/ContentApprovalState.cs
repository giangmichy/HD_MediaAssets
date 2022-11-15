using HD.Station.Contents.Data;
using HD.Workflow;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HD.Station.Contents.Censorship
{
    [Table(nameof(ContentApprovalState), Schema = "Censorship")]
    public class ContentApprovalState
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ContentApprovalId { get; set; }

        public string? CreatedUser { get; set; }

        public string Name { get; set; }

        public string? Note { get; set; }

        public DateTimeOffset CreatedDate { get; set; }
        public TaskState State { get; set; }

    }
}
