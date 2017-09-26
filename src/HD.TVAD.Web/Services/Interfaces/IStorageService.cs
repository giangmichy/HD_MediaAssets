using HD.MediaAssets.ApplicationCore.Entities.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Services
{
    public interface IStorageService : IService<Storage>
	{
        IQueryable<Storage> GetByName(string name);
	}
}
