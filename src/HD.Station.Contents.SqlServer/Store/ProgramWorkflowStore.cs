using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Stores {
    [Service(ServiceType = typeof(IProgrammeWorkflowStore))]
    public class ProgrammeWorkflowStore : StoreBase<ProgrammeWorkflow, Guid>, IProgrammeWorkflowStore {
        public ProgrammeWorkflowStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }        
    }
}
