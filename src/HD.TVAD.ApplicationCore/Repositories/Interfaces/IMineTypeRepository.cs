using HD.MediaAssets.ApplicationCore.Entities.MediaAsset;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    public interface IMineTypeRepository : IRepository<MineType>
    {
        IQueryable<MineType> GetByName(string name);
    }   
}
