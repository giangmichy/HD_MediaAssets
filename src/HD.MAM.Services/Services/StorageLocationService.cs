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
	[Service(ServiceType = typeof(IStorageLocationService))]
	public class StorageLocationService : Service<StorageLocation, IStorageLocationRepository>, IStorageLocationService
    {
		public StorageLocationService(IStorageLocationRepository repository) : base(repository)
		{
		}        
    }    
}
