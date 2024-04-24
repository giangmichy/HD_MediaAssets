using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.Security;

namespace HD.Station.Contents.Manager.Managers
{
    public class ContentRunLogsManager : ManagerBase<ContentRunLogs, Guid>, IContentRunLogsManager
    {
        public ContentRunLogsManager(IServiceProvider serviceProvider, IContentRunLogsStore contentRunLogsStore) : base(serviceProvider, contentRunLogsStore)
        {

        }

        public override async Task<IQueryable<ContentRunLogs>> QueryAsync(string filterText = null, bool includeDisabled = false)
        {
            return (await Store.Query().AuthorizeAsync(ResourceAuthorization, Operations.Read))
                .Where(a => (string.IsNullOrEmpty(filterText) || a.Issuer.Contains(filterText) || a.Content.Description.Contains(filterText)
                || a.Channel.Contains(filterText)
                ))
                ;
        }
    }
}
