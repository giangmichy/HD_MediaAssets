using HD.Station.Data;
using HD.Station.Data.MediaAssets;
using HD.Station.Models.MediaAssets.Content;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace HD.Station.Business
{
    public class ContentBusiness : BusinessBase<Content, Guid>
    {
        public ContentBusiness(AppDbContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory) :
            base(dbContext, authorizer, loggerFactory)
        {
        }
    }
}