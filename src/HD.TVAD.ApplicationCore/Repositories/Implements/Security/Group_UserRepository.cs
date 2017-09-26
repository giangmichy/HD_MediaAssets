using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Security;
using HD.MediaAssets.ApplicationCore.Repositories.Security;
using HD.MediaAssets.ApplicationCore.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories.Security
{
    [Service(ServiceType = typeof(IGroup_UserRepository))]
    public class Group_UserRepository : Repository<Group_User>, IGroup_UserRepository
    {
        public Group_UserRepository(IDataContext context)
            : base(context)
        {

        }
    }
}
