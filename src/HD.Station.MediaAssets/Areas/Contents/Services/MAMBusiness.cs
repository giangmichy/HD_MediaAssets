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
using System.Threading;
using System.Threading.Tasks;

namespace HD.Station.Areas.Contents.Services
{
    // TODO: Check user permission and add audit code
    // TODO: consider handler error better
    [Service]
    public class MAMBusiness : BusinessBase
    {
        public IDataContext db;
        public MAMBusiness(IDataContext dbContext, IAuthorizationService authorizer, ILoggerFactory loggerFactory)
            : base(dbContext, authorizer, loggerFactory)
        {
            db = DataContext;
        }
        public async Task<OperationResult> AuthorizeAsync<TEntity>(ClaimsPrincipal user, TEntity entity, Permission permission = Permission.Access)
        {
            // TODO: implement authorize logic
            await Task.Yield();
            return OperationResult.Success;
        }

        public async Task<OperationResult> AddEntityAsync<TEntity>(ClaimsPrincipal user, TEntity entity, CancellationToken cancellationToken = default(CancellationToken))
        where TEntity : class
        {
            var authResult = await AuthorizeAsync(user, entity, Permission.Create);
            if (!authResult.Succeeded)
            {
                return authResult;
            }

            try
            {
                DataContext.Add(entity);
                var result = await DataContext.SaveChangesAsync(cancellationToken);

                return OperationResult.Success;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // TODO: Correct error
                var error = Fault.Operation().ServiceStateConflict();

                return OperationResult.Failed(error);
            }
            //catch (RetryLimitExceededException ex)
            //{
            //}
            catch (Exception ex)
            {
                // TODO: better handler database exception
                var error = Fault.Operation().InternalError();

                return OperationResult.Failed(error);
            }
        }

        public async Task<OperationResult> UpdateEntityAsync<TEntity>(ClaimsPrincipal user, TEntity entity, CancellationToken cancellationToken = default(CancellationToken))
        where TEntity : class
        {
            var authResult = await AuthorizeAsync(user, entity, Permission.Update);
            if (!authResult.Succeeded)
            {
                return authResult;
            }
            try
            {
                DataContext.Update(entity);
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

        public async Task<OperationResult> DeleteEntityAsync<TEntity>(ClaimsPrincipal user, TEntity entity, CancellationToken cancellationToken = default(CancellationToken))
        where TEntity : class
        {
            var authResult = await AuthorizeAsync(user, entity, Permission.Update);
            if (!authResult.Succeeded)
            {
                return authResult;
            }
            try
            {
                DataContext.Remove(entity);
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