using HD.Station.Security;
using HD.Station.Business;
using HD.Station.Data;
using HD.Station.Data.MediaAssets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Services
{
    // TODO: Check user permission and add audit code
    // TODO: consider handler error better
    [Service]
    public class ContentMetadataProfileFieldBusiness : BusinessBase<ContentMetadataProfileField, Guid>
    {
        public ContentMetadataProfileFieldBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
        }
        public async Task<ContentMetadataProfileField> GetByIdIncludeAsync(Guid id)
        {
            return await DataContext.Query<ContentMetadataProfileField>().Include(a => a.ContentMetadataProfile).Include(a => a.ContentMetadataField).FirstOrDefaultAsync(base.CreatePredicate(id));
        }

        public IQueryable<ContentMetadataProfileField> GetContentMetadataProfileFields(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var query = DataContext.Query<ContentMetadataProfileField>().Include(a => a.ContentMetadataProfile).Include(a => a.ContentMetadataField);
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }
        public IEnumerable<ContentMetadataProfileFieldJoin> GetContentMetadataProfileFieldsJoin(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var result = (from ContentMetadataProfileField in DataContext.Query<ContentMetadataProfileField>()


                          select new ContentMetadataProfileFieldJoin()
                          {
                              Id = ContentMetadataProfileField.Id,
                              OrderNumber = ContentMetadataProfileField.OrderNumber,
                              ProfileName = ContentMetadataProfileField.ContentMetadataProfile.Name,
                              FieldName = ContentMetadataProfileField.ContentMetadataField.Name,
                              Visible = ContentMetadataProfileField.Visible,
                              Enable = ContentMetadataProfileField.Enable,
                              Searchable = ContentMetadataProfileField.Searchable,
                              Sortable = ContentMetadataProfileField.Sortable

                          });

            return result;
        }
        public IQueryable<ContentMetadataProfile> GetContentMetadataProfiles()
        {
            var query = DataContext.Query<ContentMetadataProfile>();
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }

        public IQueryable<ContentMetadataField> GetContentMetadataFields()
        {
            var query = DataContext.Query<ContentMetadataField>();
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }

    }

    public class ContentMetadataProfileFieldJoin
    {
        public ContentMetadataProfileFieldJoin()
        {
        }
        public Guid Id { get; set; }
        public int OrderNumber { get; set; }
        public string ProfileName { get; set; }
        public string FieldName { get; set; }
        public bool Visible { get; set; }
        public bool Enable { get; set; }
        public bool Searchable { get; set; }
        public bool Sortable { get; set; }

    }
}