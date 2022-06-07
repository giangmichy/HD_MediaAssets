using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Security;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents.Censorship
{
    public class RequestStore : StoreBase<Request, Guid>, IRequestStore
    {
        public RequestStore(ContentsDbContext dbContext, IServiceProvider serviceProvider) : base(dbContext, serviceProvider)
        {
        }

        public async Task<OperationResult> ActiveRequestAsync(Guid id) {
            try {
                var request = await DbContext.Set<Request>().Where(r => r.Id == id).FirstOrDefaultAsync(CancellationToken);
                if (request != null) {
                    var others = DbContext.Set<Request>().Where(r => r.ContentId == request.ContentId && r.ApprovalTypeId==request.ApprovalTypeId && r.Id!=request.Id && r.State == RequestState.Active);
                    foreach(var other in others) {
                        other.State = RequestState.Closed;
                    }
                    DbContext.UpdateRange(others);
                    await DbContext.SaveChangesAsync(CancellationToken);
                }
                return OperationResult.Success;
            }catch(Exception ex) {
                return OperationResult.Failed(ex);
            }
        }

        public override Task<(OperationResult State, Request Value)> AddAsync(Request entity) {
            entity.RequestUser = HttpContext?.User?.GetName();
            return base.AddAsync(entity);
        }

        public async Task<OperationResult> CancelRequests(Guid contentId, Guid approvalTypeId)
        {
            try
            {
                var requests = DbContext.Set<Request>().Where(r => r.ContentId == contentId && r.ApprovalTypeId==approvalTypeId && r.State == RequestState.Active);
                foreach(var request in requests)
                {
                    request.State = RequestState.Removed;
                    DbContext.Update(request);
                }
                await DbContext.SaveChangesAsync(CancellationToken);
                return OperationResult.Success;
            }catch(Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
    }
}
