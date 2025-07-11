using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HD.Workflow.Data;

namespace HD.Station.Contents.Data
{
    public partial class ProgrammeWorkflow
    {
        public Guid Id { get; set; }
        public Guid ProgrammeId { get; set; }
        public Guid WorkflowDiagramId { get; set; }
        public bool IsDefault { get; set; }

        public virtual Programme? Programme { get; set; }
        public virtual WorkflowDiagram? WorkflowDiagram { get; set; }
    }
}
