using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Services
{
    public interface ISpotService : IService<Spot>
	{
		Task<Spot> CheckExistSpot(Spot spot);
	}
}
