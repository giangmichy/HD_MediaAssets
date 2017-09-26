using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    public interface IPositionRateRepository : IRepository<PositionRate>
    {
		IQueryable<PositionRate> ListIncludeTimeBand();

	}
}
