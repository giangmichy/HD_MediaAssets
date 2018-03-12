using System;
using System.Collections.Generic;
using System.Text;
using HD.MAM.ApplicationCore.Entities.MediaAsset;
using HD.MAM.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;


namespace HD.MAM.Web.Services
{
	[Service(ServiceType = typeof(IMediaAssetService))]
	public class MediaAssetService : Service<MediaAsset, IMediaAssetRepository>, IMediaAssetService
    {
		public MediaAssetService(IMediaAssetRepository repository) : base(repository)
		{
		}
	}    
}
