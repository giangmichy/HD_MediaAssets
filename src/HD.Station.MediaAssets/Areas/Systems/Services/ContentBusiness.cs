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
    public class ContentBusiness : BusinessBase<Content, Guid>
    {
        public ContentBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
        }
        public  async Task<Content> GetByIdIncludeAsync(Guid id)
        {
            return await DataContext.Query<Content>().Include(a => a.Programme).FirstOrDefaultAsync(base.CreatePredicate(id));
        }

        public IQueryable<Content> GetContents(ClaimsPrincipal user, bool includeArchived = false)
        {
            var query = DataContext.Query<Content>();
            //if (includeDisabled == false)
            //{
            //    query = query.Where(m => m.Disabled == false);
            //}

            // TODO: Check authorization
            return query;
        }

        public IQueryable<ContentJoin> GetContentsJoin(ClaimsPrincipal user, bool includeArchived = false)
        {
            var result = (from content in DataContext.Query<Content>()


                          select new ContentJoin()
                          {
                              Id = content.Id,
                              Name = content.Name,
                              Description = content.Description,
                              Code = content.Code,
                              Duration = content.Duration,
                              Status = content.Status,
                              Archived = content.Archived,
                              Revision = content.Revision,
                              ProgrammeName = content.Programme.Name

                          });

            return result;
        }
        public IQueryable<Programme> GetProgrammes()
        {
            var query = DataContext.Query<Programme>();
            //if (includeDisabled == false)
            //{
            //    query = query.Where(m => m.Disabled == false);
            //}

            // TODO: Check authorization
            return query;
        }

    }
    public class ContentJoin
    {
        public ContentJoin()
        {
        }

        public string Code { get; set; }
        public string Description { get; set; }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public long? Duration { get; set; }
        public int Status { get; set; }
        public bool Archived { get; set; }
        public byte[] Revision { get; set; }
        public string ProgrammeName { get; set; }

    }
}