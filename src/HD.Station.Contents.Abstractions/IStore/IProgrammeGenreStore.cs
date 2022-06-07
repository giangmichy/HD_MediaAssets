using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Stores {
    public interface IProgrammeGenreStore : IStore<ProgrammeGenre, Guid> {
        Task<OperationResult> AddRangeAsync(ProgrammeGenre[] programmeGenres);
        Task<OperationResult> UpdateRangeAsync(Guid programmeId, Guid[] programmeGenreIds);
    }
}
