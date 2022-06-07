using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Stores {
    public interface IContentGenreStore : IStore<ContentGenre, Guid> {
        Task SetContentGenresAsync(Guid contentId, params Guid[] guids);
    }
}
