using HD.Station.Security;
using HD.Station.Business;
using HD.Station.Data;
using HD.Station.Data.MediaAssets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Services
{
    [Service]
    public class ContentMetadataProfileBusiness : BusinessBase<ContentMetadataProfile, Guid>
    {
        public ContentMetadataProfileBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
        }

        public IQueryable<ContentMetadataProfile> GetContentMetadataProfiles(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var query = DataContext.Query<ContentMetadataProfile>();
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }

        public async Task<OperationResult> UpdateDesignDataAsync(ClaimsPrincipal user, ContentMetadataProfile entity, CancellationToken cancellationToken = default(CancellationToken))
        {
            var authResult = await AuthorizeAsync(user, entity, Permission.Create);
            if (!authResult.Succeeded)
            {
                return authResult;
            }

            try
            {
                DataContext.Attach(entity).Property(w1 => w1.Id).IsModified = true;
                var result = await DataContext.SaveChangesAsync(cancellationToken);

                return OperationResult.Success;
            }
            catch (Exception ex)
            {
                // TODO: better handler database exception
                var error = Fault.Operation().InternalError();

                return OperationResult.Failed(error);
            }
        }
    }

}