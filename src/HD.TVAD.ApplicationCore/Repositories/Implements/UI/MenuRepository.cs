using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.UI;
using HD.MediaAssets.ApplicationCore.Repositories.UI;
using HD.MediaAssets.ApplicationCore.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories.UI
{
    [Service(ServiceType = typeof(IMenuRepository))]
    public class MenuRepository : Repository<Menu>, IMenuRepository
    {
        public MenuRepository(IDataContext context)
            : base(context)
        {

        }
    }
}
