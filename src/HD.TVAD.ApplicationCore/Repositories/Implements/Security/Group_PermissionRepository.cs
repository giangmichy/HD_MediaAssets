using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Security;
using HD.MediaAssets.ApplicationCore.Repositories.Security;
using HD.MediaAssets.ApplicationCore.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories.Security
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
