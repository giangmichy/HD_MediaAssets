using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	public interface IRepository<T> where T : class
	{
        DbSet<T> DbSet();
		IQueryable<T> List();
		Task<int> Create(T item);
		Task<int> Update(T item);
		Task<int> Delete(T item);
		IQueryable<T> Get(Guid id);        
		Task<int> SaveChanges();
	}
}
