using HD.Data;
using HD.Station.Contents.Data;
using HD.Workflow;
using HD.Workflow.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Censorship
{
    public interface IContentApprovalStore:IStateStore<CensorshipProvider>, IStore<ContentApproval,Guid>
    {
        IQueryable<ContentApproval> GetQueryByContents(IQueryable<Content> contents);
    }
}
