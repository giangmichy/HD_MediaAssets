using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.Repositories
{
	public interface IGetAllRepository<T>
	{
		IQueryable<T> List(Guid id);
	}
}
