using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Services
{
    public interface ISpotBookingService : IService<SpotBooking>
	{
		Task<int> Approve(SpotBooking spotBooking, bool approval);

	}
}
