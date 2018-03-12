using HD.Station;
using HD.MAM.ApplicationCore.Entities.Security;
using HD.MAM.ApplicationCore.Repositories.Security;
using HD.MAM.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MAM.Infrastructure.Repositories.Security
{
    [Service(ServiceType = typeof(IGroup_PermissionRepository))]
    public class Group_PermissionRepository : Repository<Group_Permission>, IGroup_PermissionRepository
    {
        public Group_PermissionRepository(IDataContext context)
            : base(context)
        {

        }
    }
}
