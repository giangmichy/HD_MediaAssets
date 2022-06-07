using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;
using HD.Station.MediaAssets;

namespace HD.Station.Contents.Manager {
    public class GenreManager : ManagerBase<Genre, Guid>, IGenreManager {

        //private IGenreStore _contentRepository;
        public GenreManager(IServiceProvider serviceProvider, IGenreStore genreStore) : base(serviceProvider, genreStore) {
            
        }
        public override async Task<IQueryable<Genre>> QueryAsync(string filterText = null, bool includeDisabled = false)
        {
            return (await base.QueryAsync())
                .Where(a => string.IsNullOrEmpty(filterText) || a.Name.Contains(filterText) || a.Description.Contains(filterText))
                .Where(a => includeDisabled || !a.Disabled)
                .OrderBy(a=>a.Name)
                ;
        }        
	}
}
