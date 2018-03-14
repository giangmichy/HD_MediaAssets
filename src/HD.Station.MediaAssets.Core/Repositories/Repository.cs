using HD.Station.MediaAssets.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.MediaAssets.Core.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected readonly Context.TVAdContext _context;
        public Repository(Context.TVAdContext context)
        {
            _context = context;
        }

        public DbSet<TEntity> Datas => _context.Set<TEntity>();

        public Task<int> InsertAsync(TEntity entry)
        {
            Datas.Add(entry);
            return SaveChangesAsync();
        }

        public Task<int> UpdateAsync(TEntity entry)
        {
            return SaveChangesAsync();
        }

        public Task<int> DeleteAsync(TEntity entry)
        {
            Datas.Remove(entry);
            return SaveChangesAsync();
        }

        public Task<int> DeleteAsync(IEnumerable<TEntity> entries)
        {
            Datas.RemoveRange(entries);
            return SaveChangesAsync();
        }

        public Task<int> SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public IDbContextTransaction BeginTransaction()
        {
            return _context.Database.BeginTransaction();
        }
    }

    public static class RepositoryExtensions
    {
        public static void RegisterRepositories(this IServiceCollection services)
        { 
            #region Storage
            services.AddScoped<IRepository<Register>, Repository<Register>>();
            services.AddScoped<IRepository<Producer>, Repository<Producer>>();
            services.AddScoped<IRepository<ProductGroup>, Repository<ProductGroup>>();

            services.AddScoped<IRepository<Storage>, Repository<Storage>>();            
            services.AddScoped<IRepository<AccessZone>, Repository<AccessZone>>();
            #endregion
        }
    }
}
