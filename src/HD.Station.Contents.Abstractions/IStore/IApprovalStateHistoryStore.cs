using HD.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents.Censorship
{
    public interface IApprovalStateHistoryStore:IStore<ApprovalStateHistory,Guid>
    {
    }
}
