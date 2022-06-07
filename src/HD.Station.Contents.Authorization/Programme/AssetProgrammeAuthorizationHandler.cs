using HD.Station.Security;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.Contents;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using HD.Station.Contents.Stores;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using HD.Workflow;
using HD.Station.Contents.Authorization;
using HD.Station.Contents.Data;
using Microsoft.Extensions.Options;

namespace HD.Station.Security
{
    public class AssetProgrammeAuthorizationHandler : BaseResourceAuthorizationHandler<OperationAuthorizationRequirement, Asset>
    {
        IContentStore _contentStore;
        ContentAuthorizationHandler _contentAuthorizationHandler;
        GroupContentAuthorizationHandler _groupContentAuthorizationHandler;
        AssetOptions _assetOptions;

        public AssetProgrammeAuthorizationHandler(IContentStore contentStore, IServiceProvider serviceProvider)
        {
            _contentStore = contentStore;
            _contentAuthorizationHandler = serviceProvider.GetService<ContentAuthorizationHandler>();
            _groupContentAuthorizationHandler = serviceProvider.GetService<GroupContentAuthorizationHandler>();
            _assetOptions = serviceProvider.GetService<IOptionsSnapshot<AssetOptions>>().Value;
        }

        public override string ClaimPrefix => ProgrammeAuthorizationOptions.ProgrammeClaimPrefix;

        public override async Task<bool> AuthorizeAsync(ClaimsPrincipal claimsPrincipal, OperationAuthorizationRequirement operation, Asset resource)
        {
            if (claimsPrincipal.IsGod() || claimsPrincipal.IsAdministrator()) { return true; }
            if(resource.AssetTypeId == _assetOptions.AssetTypes.Thumbnail)
            {
                return true;
            }
            if ((resource?.ContentId).HasValue && (_contentAuthorizationHandler!=null || _groupContentAuthorizationHandler!=null))
            {
                var content = await _contentStore.ReadByIdAsync(resource.ContentId.Value);
                if (content != null)
                {
                    return await ProgrammeAuthorizeAsync(claimsPrincipal, operation, resource, content)
                        && await GroupAuthorizeAsync(claimsPrincipal, operation, resource, content);
                }
            }
            return true;
        }

        async Task<bool> ProgrammeAuthorizeAsync(ClaimsPrincipal claimsPrincipal, OperationAuthorizationRequirement operation, Asset resource, Content content)
        {
            if(_contentAuthorizationHandler == null)
            {
                return true;
            }
            if (operation.IsEquals(AssetOperations.Download))
            {
                if (resource.ReferenceType == ReferenceType.Web || resource.AssetTypeId == _assetOptions.AssetTypes.Web)
                {
                    return await _contentAuthorizationHandler.AuthorizeAsync(claimsPrincipal, ContentOperations.Read, content);
                }
                return await _contentAuthorizationHandler.AuthorizeAsync(claimsPrincipal, ContentOperations.Download, content);
            }
            return await _contentAuthorizationHandler.AuthorizeAsync(claimsPrincipal, new OperationAuthorizationRequirement { Name = operation.Name }, content);
        }
        async Task<bool> GroupAuthorizeAsync(ClaimsPrincipal claimsPrincipal, OperationAuthorizationRequirement operation, Asset resource, Content content)
        {
            if (_groupContentAuthorizationHandler == null)
            {
                return true;
            }
            if (operation.IsEquals(AssetOperations.Download))
            {
                if (resource.ReferenceType == ReferenceType.Web || resource.AssetTypeId == _assetOptions.AssetTypes.Web)
                {
                    return await _groupContentAuthorizationHandler.AuthorizeAsync(claimsPrincipal, ContentOperations.Read, content);
                }
                return await _groupContentAuthorizationHandler.AuthorizeAsync(claimsPrincipal, ContentOperations.Download, content);
            }
            return await _groupContentAuthorizationHandler.AuthorizeAsync(claimsPrincipal, new OperationAuthorizationRequirement { Name = operation.Name }, content);
        }

        public override async Task<IQueryable<Asset>> QueryAuthorizeAsync(ClaimsPrincipal claimsPrincipal, OperationAuthorizationRequirement operation, IQueryable<Asset> queryable)
        {
            return queryable;
            if (claimsPrincipal.IsInRole("god") || claimsPrincipal.IsAdministrator()
                ||( _contentAuthorizationHandler==null && _groupContentAuthorizationHandler==null)) { return queryable; }
            if (typeof(WorkflowAuthorizationRequirement).IsAssignableFrom(operation.GetType())) { return queryable; }

            var contentIds = queryable.Select(a => a.ContentId);
            var contents = _contentStore.Query().Where(c => contentIds.Contains(c.Id));
            if (_contentAuthorizationHandler != null)
            {
                contents = await _contentAuthorizationHandler.QueryAuthorizeAsync(claimsPrincipal, new OperationAuthorizationRequirement { Name = operation.Name }, contents);
            }
            if (_groupContentAuthorizationHandler != null)
            {
                contents = await _groupContentAuthorizationHandler.QueryAuthorizeAsync(claimsPrincipal, new OperationAuthorizationRequirement { Name = operation.Name }, contents);
            }
            return queryable.Where(a => a.ContentId.HasValue && contents.Select(c => c.Id).Contains(a.ContentId.Value));
        }

        protected new async Task HandleRequirementAsync(AuthorizationHandlerContext context, AssetOperationAuthorizationRequirement requirement, Asset resource) {
            var authorized = await AuthorizeAsync(context.User, requirement, resource);
            if (!authorized) {
                context.Fail();
            }
        }
    }
}
