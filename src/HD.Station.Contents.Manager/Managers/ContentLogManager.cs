using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using HD.Station.Security;

namespace HD.Station.Contents.Manager
{
    public class ContentLogManager : ManagerBase<ContentLog,Guid>, IContentLogManager
    {
        public ContentLogManager(IServiceProvider serviceProvider, IContentLogStore contentLogStore) : base(serviceProvider, contentLogStore)
        {

        }

        public override async Task<IQueryable<ContentLog>> QueryAsync(string filterText = null, bool includeDisabled = false)
        {
            return (await Store.Query().AuthorizeAsync(ResourceAuthorization, Operations.Read))
                .Where(a=>(string.IsNullOrEmpty(filterText) || a.Name.Contains(filterText) || a.Description.Contains(filterText)
                || a.User.Contains(filterText)
                ))
                ;
        }
    }
}
