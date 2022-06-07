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
	}
}
