using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.Services
{
    public interface IGetAllById<TEntity> where TEntity : class
	{
		Task<List<TEntity>> GetAll(Guid id);
	}
}
