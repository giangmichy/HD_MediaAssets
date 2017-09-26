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
	[Service(ServiceType = typeof(ISpotService))]
	public class SpotService : Service<Spot, ISpotRepository>, ISpotService
	{
		private ISpotRepository _spotRepository;
		public SpotService(ISpotRepository spotRepository): base(spotRepository)
		{

			_spotRepository = spotRepository;
		}		

		public Task<Spot> CheckExistSpot(Spot spot)
		{
			return _spotRepository.Get(spot);
		}
	}
}
