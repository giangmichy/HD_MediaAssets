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
    public class AssetTypeBusiness : BusinessBase<AssetType, Guid>
    {
        public AssetTypeBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
        }
        public  async Task<AssetType> GetByIdIncludeAsync(Guid id)
        {
            return await DataContext.Query<AssetType>().Include(a => a.StorageLocation).FirstOrDefaultAsync(base.CreatePredicate(id));
        }

        public IQueryable<AssetType> GetAssetTypes(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var query = DataContext.Query<AssetType>().Include(a => a.StorageLocation);
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }
        public List<AssetTypeJoin> GetAssetTypesJoin(ClaimsPrincipal user, bool includeDisabled = false)
        {
            var result = (from assettype in DataContext.Query<AssetType>()
                          
                          
                          select new AssetTypeJoin()
                          {
                              Id = assettype.Id,
                              Name = assettype.Name,
                              Description = assettype.Description,
                              StorageLocationName = assettype.StorageLocation.Name,
                              DefaultPath = assettype.DefaultPath
                              
                          }).ToList();

            return result;
        }
        public IQueryable<StorageLocation> GetStorageLocations()
        {
            var query = DataContext.Query<StorageLocation>();
            /* if (includeDisabled == false)
             {
                 query = query.Where(m => m.Disabled == false);
             }*/

            // TODO: Check authorization
            return query;
        }

    }

    public class AssetTypeJoin
    {
        public AssetTypeJoin()
        {
        }

        public string DefaultPath { get; set; }
        public string Description { get; set; }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string StorageLocationName { get; set; }
    }
}