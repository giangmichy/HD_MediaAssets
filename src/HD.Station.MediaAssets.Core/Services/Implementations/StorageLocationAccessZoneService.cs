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
	[Service(ServiceType = typeof(IStorageLocationAccessZoneService))]
	public class StorageLocationAccessZoneService : Service<StorageLocationAccessZone, IStorageLocationAccessZoneRepository>, IStorageLocationAccessZoneService
    {
		public StorageLocationAccessZoneService(IStorageLocationAccessZoneRepository repository) : base(repository)
		{
		}        
    }    
}
