using HD.Station.Contents.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents
{
	public interface IContentEpisodeManager : IManager<ContentEpisode,Guid>
	{
		Task<(OperationResult State, ContentEpisode Value)> GetInfoContentEpisode(Guid contentId);
        Task<IQueryable<ContentEpisode>> GetInfoContentEpisode();
	}
}
