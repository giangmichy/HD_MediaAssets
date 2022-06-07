using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Manager
{
	public class ContentEpisodeManager : ManagerBase<ContentEpisode, Guid>, IContentEpisodeManager
	{
		public ContentEpisodeManager(IServiceProvider serviceProvider, IContentEpisodeStore contentEpisodeStore) : base(serviceProvider, contentEpisodeStore)
		{

		}

		Task<(OperationResult State, ContentEpisode Value)> IContentEpisodeManager.GetInfoContentEpisode(Guid contentId)
		{
			return base.GetByIdAsync(contentId);
		}

        public async Task<IQueryable<ContentEpisode>> GetInfoContentEpisode()
        {
            return await base.QueryAsync();
        }
	}
}
