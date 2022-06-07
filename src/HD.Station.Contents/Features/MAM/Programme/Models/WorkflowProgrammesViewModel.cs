using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Contents.Models {
    public class WorkflowProgrammesViewModel {
        public Guid WorkflowId { get; set; }
        public Guid[] ProgrammeIds { get; set; }
        public Guid[] AllProgrammeIds { get; set; }
    }
}
