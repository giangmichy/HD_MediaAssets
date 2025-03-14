using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;

namespace HD.Station.Contents.Manager {
    public class AgencyManager : ManagerBase<Agency, Guid>, IAgencyManager
    {

        //private IGenreStore _contentRepository;
        public AgencyManager(IServiceProvider serviceProvider, IAgencyStore genreStore) : base(serviceProvider, genreStore) {
            
        }
           
	}
}
