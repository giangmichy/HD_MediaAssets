using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using HD.Workflow.Data;

namespace HD.Station.Contents.Data
{
    [Table(nameof(ActivityRunning), Schema = "Workflow")]
    public class ActivityRunningModel:ActivityRunning
    {
        [ForeignKey(nameof(ContentId))]
        public virtual Content Content { get; set; }
    }
}
