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
	public abstract class TypeRepository<T> : ITypeRepository<T> where T : class
	{
		protected IDataContext _context;
		public TypeRepository(IDataContext context)
		{
			_context = context;
		}
		public virtual IQueryable<T> List()
        {
            return (_context as DbContext).Set<T>();
        }
	}
}
