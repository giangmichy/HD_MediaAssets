
using HD.MediaAssets.ApplicationCore.Entities;
using HD.MediaAssets.ApplicationCore.Entities.Security;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace HD.MediaAssets.ApplicationCore.Repositories.Security
{
    public interface IGroupRepository : IRepository<Group>
    {
        Task<bool> IsInRole(Group group, Guid permissionId);
    }
}
