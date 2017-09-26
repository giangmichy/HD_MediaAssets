using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Security;
using HD.MediaAssets.ApplicationCore.Repositories.Security;
using HD.MediaAssets.ApplicationCore.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories.Security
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
