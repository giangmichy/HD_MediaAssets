using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Security;
using HD.MediaAssets.ApplicationCore.Repositories.Security;
using HD.MediaAssets.ApplicationCore.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories.Security
{
    [Service(ServiceType = typeof(IUser_PermissionRepository))]
    public class User_PermissionRepository : Repository<User_Permission>, IUser_PermissionRepository
    {
        public User_PermissionRepository(IDataContext context)
            : base(context)
        {

        }
    }
}
