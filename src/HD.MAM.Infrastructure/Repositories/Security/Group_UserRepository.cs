using HD.Station;
using HD.MAM.ApplicationCore.Entities.Security;
using HD.MAM.ApplicationCore.Repositories.Security;
using HD.MAM.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MAM.Infrastructure.Repositories.Security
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
