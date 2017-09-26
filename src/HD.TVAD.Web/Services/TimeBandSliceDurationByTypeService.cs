using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;

namespace HD.MediaAssets.Web.Services
{
	[Service(ServiceType = typeof(ITimeBandSliceDurationByTypeService))]
	public class TimeBandSliceDurationByTypeService : Service<TimeBandSliceDurationByType, ITimeBandSliceDurationByTypeRepository>, ITimeBandSliceDurationByTypeService
	{
		public TimeBandSliceDurationByTypeService(ITimeBandSliceDurationByTypeRepository repository) : base(repository)
		{
		}
	}
}
