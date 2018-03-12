using HD.Station;
using HD.MAM.ApplicationCore.Entities.Security;
using HD.MAM.ApplicationCore.Repositories.Security;
using HD.MAM.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MAM.Infrastructure.Repositories.Security
{
    [Service(ServiceType = typeof(IPermissionRepository))]
    public class PermissionRepository : Repository<Permission>, IPermissionRepository
    {
        public PermissionRepository(IDataContext context)
            : base(context)
        {

        }
    }
}
