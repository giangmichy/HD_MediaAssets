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
    public class ContentMetadataTypeBusiness : BusinessBase<ContentMetadataType, Guid>
    {
        public ContentMetadataTypeBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
        }

        public IQueryable<ContentMetadataType> GetContentMetadataTypes(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var query = DataContext.Query<ContentMetadataType>();
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }
        
    }
   
}