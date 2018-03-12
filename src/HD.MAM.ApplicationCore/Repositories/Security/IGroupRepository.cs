
using HD.MAM.ApplicationCore.Entities;
using HD.MAM.ApplicationCore.Entities.Security;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.MAM.ApplicationCore.Repositories.Security
{
    public interface IGroupRepository : IRepository<Group>
    {
        Task<bool> IsInRole(Group group, Guid permissionId);
    }
}
