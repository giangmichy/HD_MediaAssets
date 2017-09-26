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
	[Service(ServiceType = typeof(ISpotBookingService))]
	public class SpotBookingService : Service<SpotBooking, ISpotBookingRepository>, ISpotBookingService
	{
		public SpotBookingService(ISpotBookingRepository repository) : base(repository)
		{
		}

		public Task<int> Approve(SpotBooking spotBooking, bool approval)
		{
			throw new NotImplementedException();
		}
	}
}
