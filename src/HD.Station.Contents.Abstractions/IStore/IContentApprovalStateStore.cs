using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;

namespace HD.Station.Contents.Censorship
{
    public interface IContentApprovalStateStore : IStore<ContentApprovalState, Guid>
    {
    }
}
