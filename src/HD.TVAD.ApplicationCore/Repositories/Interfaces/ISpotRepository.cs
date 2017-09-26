using HD.MediaAssets.ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
    public interface ISpotRepository : IRepository<Spot>
    {
		Task<Spot> Get(Spot spot);
    }
}
