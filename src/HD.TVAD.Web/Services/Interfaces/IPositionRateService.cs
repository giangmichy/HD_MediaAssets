using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HD.MediaAssets.Web.Services
{
    public interface IPositionRateService : IService<PositionRate>
	{
		IQueryable<PositionRate> GetAllIncludeTimeBand();
	}
}
