using HD.Data;
using HD.Station.Contents.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Stores
{
	public interface IContentEpisodeStore : IStore<ContentEpisode,Guid> 
	{
        Task<OperationResult> UpdateAsync(ContentEpisode entity);
        Task<OperationResult> UpdatePropertiesAsync(Guid contentId, IDictionary<string, object> parameters);
    }
}
