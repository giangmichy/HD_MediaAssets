using HD.MediaAssets.ApplicationCore.Entities.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    public interface IStorageRepository : IRepository<Storage>
    {
        IQueryable<Storage> GetByName(string name);
    }   
}
