using HD.Station.Security;
using HD.Station.Business;
using HD.Station.Data;
using HD.Station.Data.MediaAssets;
using HD.Station.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Services
{
    // TODO: Check user permission and add audit code
    // TODO: consider handler error better
    [Service]
    public class StorageLocationBusiness : BusinessBase<StorageLocation, Guid>
    {
        public StorageLocationBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
        }

        public IQueryable<StorageLocation> GetStorageLocations(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var query = DataContext.Query<StorageLocation>();
            /*   if (includeDisabled == false)
               {
                   query = query.Where(m => m.StorageType == StorageType.Offline);
               }*/

            // TODO: Check authorization
            return query;
        }
    }
}