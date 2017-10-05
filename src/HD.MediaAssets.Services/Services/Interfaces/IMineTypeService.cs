using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Services
{
	public interface IMineTypeService : IService<MineType>
	{
        IQueryable<MineType> GetByName(string name);
    }    
}
