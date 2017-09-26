using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.MediaAssets.ApplicationCore.Data;
using HD.Station;

namespace HD.MediaAssets.Web.Services
{
	[Service(ServiceType = typeof(ITimeBandService))]
	public class TimeBandService : Service<TimeBand, ITimeBandRepository>, ITimeBandService
	{
		public TimeBandService(ITimeBandRepository repository) : base(repository)
		{
		}
	}
}
