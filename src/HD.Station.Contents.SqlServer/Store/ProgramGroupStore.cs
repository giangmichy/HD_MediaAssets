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
    public class ProgrammeGroupStore : StoreBase<ProgrammeGroup, Guid>, IProgrammeGroupStore {
        public ProgrammeGroupStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }
        
    }
}
