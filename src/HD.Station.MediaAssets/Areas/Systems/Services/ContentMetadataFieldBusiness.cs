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
    public class ContentMetadataFieldBusiness : BusinessBase<ContentMetadataField, Guid>
    {
        public ContentMetadataFieldBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
        }
        public async Task<ContentMetadataField> GetByIdIncludeAsync(Guid id)
        {
            return await DataContext.Query<ContentMetadataField>().Include(a => a.ContentMetadataFieldType).Include(a => a.ContentMetadataType).FirstOrDefaultAsync(base.CreatePredicate(id));
        }

        public IQueryable<ContentMetadataField> GetContentMetadataFields(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var query = DataContext.Query<ContentMetadataField>().Include(a => a.ContentMetadataFieldType).Include(a => a.ContentMetadataType);
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }

        public IQueryable<ContentMetadataValue> GetContentMetadataValues(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var query = DataContext.Query<ContentMetadataValue>().Include(a => a.ContentMetadataField);
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }
        public IEnumerable<ContentMetadataFieldJoin> GetContentMetadataFieldsJoin(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var result = (from ContentMetadataField in DataContext.Query<ContentMetadataField>()


                          select new ContentMetadataFieldJoin()
                          {
                              Id = ContentMetadataField.Id,
                              Name = ContentMetadataField.Name,
                              Description = ContentMetadataField.Description,
                              TypeName = ContentMetadataField.ContentMetadataType.Name,
                              FieldTypeName = ContentMetadataField.ContentMetadataFieldType.Name,
                              Mask = ContentMetadataField.Mask,
                              Pattern = ContentMetadataField.Pattern,
                              DefaultValue = ContentMetadataField.DefaultValue,
                              ValueOptionSql = ContentMetadataField.ValueOptionSql,
                              Label = ContentMetadataField.Label,
                              Disabled = ContentMetadataField.Disabled

                          });

            return result;
        }

        //public IEnumerable<ContentMetadataValueJoin> GetContentMetadataValuesJoin(ClaimsPrincipal user, bool includeDisabled = false)
        //{
        //    var result = (from ContentMetadataValue in DataContext.Query<ContentMetadataValue>()


        //                  select new ContentMetadataValueJoin()
        //                  {
        //                      Id = ContentMetadataValue.Id,
        //                      FieldName = ContentMetadataValue.ContentMetadataField.Name,
        //                      Value = ContentMetadataValue.Value
        //                  });

        //    return result;
        //}
        public IQueryable<ContentMetadataType> GetContentMetadataTypes()
        {
            var query = DataContext.Query<ContentMetadataType>();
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
        public IQueryable<ContentMetadataFieldType> GetContentMetadataFieldTypes()
        {
            var query = DataContext.Query<ContentMetadataFieldType>();
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }
    }

    public class ContentMetadataFieldJoin
    {
        public ContentMetadataFieldJoin()
        {
        }
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }
         public string Label { get; set; }

        public bool Disabled { get; set; }

        public string DefaultValue { get; set; }

        public string Mask { get; set; }

        public string Pattern { get; set; }

        public string ValueOptionSql { get; set; }

        public string FieldTypeName { get; set; }

        public string TypeName { get; set; }

    }
    //public class ContentMetadataValueJoin
    //{
    //    public ContentMetadataValueJoin()
    //    {
    //    }
    //    public Guid Id { get; set; }
    //    public string FieldName { get; set; }
    //    public string Value { get; set; }
    //}
}