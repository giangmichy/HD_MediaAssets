using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.MediaAssets.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station.MediaAssets.Core.Services;
using HD.Station.MediaAssets.Entities;

namespace HD.Station.MediaAssets.Services
{
	[Service(ServiceType = typeof(IAssetTypeService))]
	public class AssetTypeService : Service<AssetType, IAssetTypeRepository>, IAssetTypeService
    {
		public AssetTypeService(IAssetTypeRepository repository) : base(repository)
		{
		}        
    }    
}
