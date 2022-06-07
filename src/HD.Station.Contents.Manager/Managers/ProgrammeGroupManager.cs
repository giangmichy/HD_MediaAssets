using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using System.Linq;
using HD.Station.Contents.Stores;
using System.Runtime.CompilerServices;
using HD.Station.Security;

namespace HD.Station.Contents.Manager {
    public class ProgrammeGroupManager : ManagerBase<ProgrammeGroup, Guid>, IProgrammeGroupManager {
        private ICurrentUserAccessor _currentUserAccessor;
        public ProgrammeGroupManager(IServiceProvider serviceProvider, IProgrammeGroupStore store, ICurrentUserAccessor currentUserAccessor) : base(serviceProvider, store)
        {
            _currentUserAccessor = currentUserAccessor;
        }

        public override async Task<IQueryable<ProgrammeGroup>> QueryAsync(string filterText = null, bool includeDisabled = false)
        {
            return (await base.QueryAsync())
                .Where(a => string.IsNullOrEmpty(filterText) || a.Name.Contains(filterText) || a.Description.Contains(filterText))
                .Where(a => includeDisabled || !a.Disabled)
                .OrderByDescending(c=>c.CreatedDate)
                ;
        }

        public override Task<(OperationResult State, ProgrammeGroup EditItem)> AddAsync(ProgrammeGroup model)
        {
            model.CreatedUser = _currentUserAccessor.ClaimsPrincipal.GetName();
            model.CreatedDate = DateTimeOffset.Now;
            return base.AddAsync(model);
        }
        public override Task<OperationResult> UpdateAsync(ProgrammeGroup model)
        {
            model.LastModifiedUser = _currentUserAccessor.ClaimsPrincipal.GetName();
            model.LastModified = DateTimeOffset.Now;
            return base.UpdateAsync(model);
        }
    }
}
