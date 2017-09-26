using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.UI;
using HD.MediaAssets.ApplicationCore.Repositories.UI;
using HD.MediaAssets.ApplicationCore.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories.UI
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
