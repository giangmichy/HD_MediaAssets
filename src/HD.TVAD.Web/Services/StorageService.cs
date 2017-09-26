using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HD.Station;
using HD.MediaAssets.ApplicationCore.Entities.Storage;

namespace HD.MediaAssets.Web.Services
{
	[Service(ServiceType = typeof(IStorageService))]
	public class StorageService : Service<Storage, IStorageRepository>, IStorageService
    {
		public StorageService(IStorageRepository repository) : base(repository)
		{
		}

        public IQueryable<Storage> GetByName(string name)
        {
            return _repository.GetByName(name);
        }
    }    
}
