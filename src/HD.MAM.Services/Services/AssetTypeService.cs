using System;
using System.Collections.Generic;
using System.Text;
using HD.MAM.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;
using HD.MAM.ApplicationCore.Entities.MediaAsset;

namespace HD.MAM.Web.Services
{
	[Service(ServiceType = typeof(IAssetTypeService))]
	public class AssetTypeService : Service<AssetType, IAssetTypeRepository>, IAssetTypeService
    {
		public AssetTypeService(IAssetTypeRepository repository) : base(repository)
		{
		}        
    }    
}
