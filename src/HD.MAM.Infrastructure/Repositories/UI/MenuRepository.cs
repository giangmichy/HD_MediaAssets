using HD.Station;
using HD.MAM.ApplicationCore.Entities.UI;
using HD.MAM.ApplicationCore.Repositories.UI;
using HD.MAM.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MAM.Infrastructure.Repositories.UI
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
