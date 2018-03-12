using HD.Station;
using HD.MAM.ApplicationCore.Entities.UI;
using HD.MAM.ApplicationCore.Repositories.UI;
using HD.MAM.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MAM.Infrastructure.Repositories.UI
{
    [Service(ServiceType = typeof(IMenu_PermissionRepository))]
    public class Menu_PermissionRepository : Repository<Menu_Permission>, IMenu_PermissionRepository
    {
        public Menu_PermissionRepository(IDataContext context)
            : base(context)
        {

        }
    }
}
