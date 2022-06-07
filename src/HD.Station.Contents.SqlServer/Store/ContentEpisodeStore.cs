using HD.Data;
using HD.Station.Contents.Data;
using System;
using System.Collections.Generic;
using System.Text;
using HD.Station.Contents.Stores;

namespace HD.Station.Contents.SqlServer.Stores
{
	public class ContentEpisodeStore : StoreBase<ContentEpisode, Guid>, IContentEpisodeStore
	{
		private ContentsDbContext _contentsDbContext;
		public ContentEpisodeStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider)
		{
			_contentsDbContext = dbContext;
		}
	}
}
