using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.SqlServer.Stores
{
	public class OTTStore : StoreBase<OTT, Guid>, IOTTStore
	{
		private ContentsDbContext _contentsDbContext;
		public OTTStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider)
		{
			_contentsDbContext = dbContext;
		}

        public async override Task<OperationResult> UpdateAsync(OTT entity) {
            try
            {
                var attachedObj = DbContext.Set<OTT>().Local.SingleOrDefault(o => o.Id == entity.Id);
                if (attachedObj != null)
                {
                    DbContext.Entry(attachedObj).State = EntityState.Detached;
                }
                var entry = DbContext.Entry(await DbContext.Set<OTT>().FirstOrDefaultAsync(c => c.Id == entity.Id));
                if (entry != null)
                {
                    entry.CurrentValues.SetValues(entity);
                    if(entry.Properties.Any(p  => p.IsModified))
                    {
                        await DbContext.SaveChangesAsync();
                    }
                }
                return OperationResult.Success;
            }catch(Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
    }
}
