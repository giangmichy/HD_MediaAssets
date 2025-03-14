using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;

namespace HD.Station.Contents.Manager {
    public class AccountInfoManager : ManagerBase<AccountInfo, Guid>, IAccountInfoManager {

        //private IGenreStore _contentRepository;
        public AccountInfoManager(IServiceProvider serviceProvider, IAccountInfoStore genreStore) : base(serviceProvider, genreStore) {
            
        }
           
	}
}
