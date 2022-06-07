using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;

namespace HD.Station.Contents.Stores {
    public interface IProgrammeStore : IStore<Programme, Guid> {
        Task UpdateRangeAsync(IEnumerable<Programme> data);
    }
}
