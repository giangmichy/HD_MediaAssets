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
	[Service(ServiceType = typeof(IStorageLocationAccessTypeService))]
	public class StorageLocationAccessTypeService : Service<StorageLocationAccessType, IStorageLocationAccessTypeRepository>, IStorageLocationAccessTypeService
    {
		public StorageLocationAccessTypeService(IStorageLocationAccessTypeRepository repository) : base(repository)
		{
		}        
    }    
}
