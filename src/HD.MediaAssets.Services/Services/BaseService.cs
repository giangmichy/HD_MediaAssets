using System;
using System.Collections.Generic;
using System.Text;
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Repositories;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HD.MediaAssets.Web.Services
{
	public class Service<TEntity, TRepository> : IService<TEntity> where TEntity : class  where TRepository : IRepository<TEntity>
	{
		protected TRepository _repository;
		public Service(TRepository repository)
		{
			_repository = repository;
		}
		public Task<int> Create(TEntity entity)
		{
			return _repository.Create(entity);
		}

		public Task<int> Delete(TEntity entity)
		{
			return _repository.Delete(entity);
		}

		public IQueryable<TEntity> GetAll()
		{
			return _repository.List();
		}

		public IQueryable<TEntity> Get(Guid id)
		{
			return _repository.Get(id);
		}        
        public Task<int> Update(TEntity entity)
		{
			return _repository.Update(entity);
		}        
    }
}
