using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Censorship;

namespace HD.Station.Contents.Manager.Managers
{
    public class ContentApprovalManager : ManagerBase<ContentApproval, Guid>, IContentApprovalManager
    {
        public ContentApprovalManager(IServiceProvider serviceProvider, IContentApprovalStore contentRepository) : base(serviceProvider, contentRepository)
        {

        }
    }

}
