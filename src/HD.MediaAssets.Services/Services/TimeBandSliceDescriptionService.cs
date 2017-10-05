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
	[Service(ServiceType = typeof(ITimeBandSliceDescriptionService))]
	public class TimeBandSliceDescriptionService : Service<TimeBandSliceDescription, ITimeBandSliceDescriptionRepository>, ITimeBandSliceDescriptionService
	{
		public TimeBandSliceDescriptionService(ITimeBandSliceDescriptionRepository repository) : base(repository)
		{
		}
	}
}
