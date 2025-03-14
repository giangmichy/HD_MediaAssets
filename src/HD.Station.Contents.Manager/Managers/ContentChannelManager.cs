using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;

namespace HD.Station.Contents.Manager {
    public class ContentChannelManager : ManagerBase<ContentChannel, Guid>, IContentChannelManager
    {

        //private IGenreStore _contentRepository;
        public ContentChannelManager(IServiceProvider serviceProvider, IContentChannelStore genreStore) : base(serviceProvider, genreStore) {
            
        }
           
	}
}
