using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HD.Station.Contents.Data;
using HD.Workflow;

namespace HD.Station.Contents.Censorship
{
    [Table(nameof(ContentApproval), Schema = "Censorship")]
    public class ContentApproval
    {
        [Key]
        public Guid Id { get; set; }

        public Guid? WorkflowId { get; set; }

        public Guid? ActivityId { get; set; }

        //[ForeignKey(nameof(WorkflowId))]
        //public virtual Workflow.Data.Workflow Workflow { get; set; }

        public string? CreatedUser { get; set; }

        public string? StateName { get; set; }

        public string? Note { get; set; }

        public DateTimeOffset CreatedDate { get; set; }
        public TaskState State { get; set; }

        public Guid? ContentId { get; set; }
        [ForeignKey(nameof(ContentId))]
        public virtual Content Content { get; set; }
    }
}
