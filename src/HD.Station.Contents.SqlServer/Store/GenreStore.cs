using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.SqlServer.Stores {
    [Service(ServiceType = typeof(IGenreStore))]
    public class GenreStore : StoreBase<Genre, Guid>, IGenreStore {
        public GenreStore(ContentsDbContext context, IServiceProvider serviceProvider) : base(context, serviceProvider) {
        }

        public async override Task<Genre> GetByIdAsync(Guid id) {
            return await Query().Where(a => a.Id == id).FirstOrDefaultAsync();

        }
        public override IQueryable<Genre> Query() {
            return base.Query();
        }
    }
}
