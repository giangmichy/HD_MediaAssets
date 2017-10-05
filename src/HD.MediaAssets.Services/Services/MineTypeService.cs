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
	[Service(ServiceType = typeof(IMineTypeService))]
	public class MineTypeService : Service<MineType, IMineTypeRepository>, IMineTypeService
    {
		public MineTypeService(IMineTypeRepository repository) : base(repository)
		{
		}
        public IQueryable<MineType> GetByName(string name)
        {
            return _repository.GetByName(name);
        }
    }    
}
