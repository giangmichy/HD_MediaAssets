using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.Security;
using HD.Station.MediaAssets;
using HD.Workflow.Data;
using HD.Workflow;
using HD.Station.Contents.Censorship;
using HD.Station.Security.Data;
using HD.Station.HumanResource;
using HD.Station.MediaAssets.Data;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;


namespace HD.Station.Contents.Manager
{
    public class ContentDeletedManager : ManagerBase<ContentDeleted, Guid>, IContentDeletedManager
    {
        public ContentDeletedManager(IServiceProvider serviceProvider, IContentDeletedStore contentRepository) : base(serviceProvider, contentRepository)
        {
            
        }

        public override async Task<IQueryable<ContentDeleted>> QueryAsync(string filterText = null, bool includeDisabled = false)
        {
            return (await Store.Query().AuthorizeAsync(ResourceAuthorization, Operations.Read))
                .Where(a => (string.IsNullOrEmpty(filterText) || a.Name.Contains(filterText) || a.Description.Contains(filterText)
                || a.RemovedUser.Contains(filterText)
                || a.Status.StringValue().Contains(filterText)
                ))
                ;
        }
    }
}
