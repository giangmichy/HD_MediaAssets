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
	[Service(ServiceType = typeof(ITimeBandBaseService))]
	public class TimeBandBaseService : Service<TimeBandBase, ITimeBandBaseRepository>, ITimeBandBaseService
	{
		public TimeBandBaseService(ITimeBandBaseRepository repository) : base(repository)
		{
		}
	}
}
