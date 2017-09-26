using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Data;
using System.Threading.Tasks;
using HD.MediaAssets.ApplicationCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HD.MediaAssets.ApplicationCore.Repositories
{
	public abstract class Repository<T> : IRepository<T> where T : class
	{
		protected IDataContext _context;
		public Repository(IDataContext context)
		{
			_context = context;
		}

		public Task<int> Create(T item)
		{
			_context.Add(item);
			return SaveChanges();
		}

		public Task<int> Delete(T item)
		{
			_context.Remove(item);
			return SaveChanges();
		}

		public virtual IQueryable<T> Get(Guid id)
        {
            var obj = DbSet().Find(id);
            return List().Where(t => t == obj);
        }        
        public virtual DbSet<T> DbSet()
        {
            return (_context as DbContext).Set<T>();
        }

		public virtual IQueryable<T> List()
        {
            return (_context as DbContext).Set<T>();
        }

		public Task<int> SaveChanges()
		{
			return _context.SaveChangesAsync();
		}

		public Task<int> Update(T item)
		{
			_context.Update(item);
			return SaveChanges();
		}
	}
}
