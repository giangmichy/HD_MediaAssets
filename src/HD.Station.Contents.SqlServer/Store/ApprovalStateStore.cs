using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Security;
using Microsoft.EntityFrameworkCore;

namespace HD.Station.Contents.Censorship {
    public class ApprovalStateStore : StoreBase<ApprovalState, Guid>, IApprovalStateStore {
        public ApprovalStateStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider) {
        }

        public async Task<ApprovalState> ApproveRequestByLevelAsync(ApprovalState state) {
            state.Approver = HttpContext?.User?.GetName();
            ApprovalState approval = null;
            if (state.RequestId != Guid.Empty && state.ApprovalLevelId!=Guid.Empty) {

                approval = await DbContext.Set<ApprovalState>()
                    .Where(a => a.RequestId == state.RequestId && a.ApprovalLevelId == state.ApprovalLevelId)
                    .FirstOrDefaultAsync(CancellationToken);
            }
            else {
                throw new ArgumentNullException("RequestId and ApprovalLevelId is required");
            }
            if (approval == null) {

                var Entry = DbContext.Add(state);
                await DbContext.SaveChangesAsync(CancellationToken);
                approval = Entry.Entity;
            }
            else {
                approval.State = state.State;
                approval.Reason = state.Reason;
                approval.Approver = state.Approver;
                approval.ApprovalDate = DateTimeOffset.UtcNow;

                await DbContext.SaveChangesAsync(CancellationToken);
            }

            return approval;

        }
    }
}
