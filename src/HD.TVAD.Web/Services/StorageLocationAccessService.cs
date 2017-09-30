using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;

namespace HD.MediaAssets.Web.Services
{
	[Service(ServiceType = typeof(IStorageLocationAccessService))]
	public class StorageLocationAccessService : Service<StorageLocationAccess, IStorageLocationAccessRepository>, IStorageLocationAccessService
    {
		public StorageLocationAccessService(IStorageLocationAccessRepository repository) : base(repository)
		{
		}        
    }    
}
