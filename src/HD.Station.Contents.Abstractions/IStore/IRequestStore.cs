using HD.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Censorship
{
    public interface IRequestStore:IStore<Request, Guid>
    {
        Task<OperationResult> CancelRequests(Guid contentId, Guid approvalTypeId);
        Task<OperationResult> ActiveRequestAsync(Guid id);
    }
}
