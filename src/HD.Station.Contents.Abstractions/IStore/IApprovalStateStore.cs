using HD.Data;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Censorship
{
    public interface IApprovalStateStore:IStore<ApprovalState,Guid>
    {
        Task<ApprovalState> ApproveRequestByLevelAsync(ApprovalState state);
    }
}
