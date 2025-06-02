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
        private IContentRunLogsStore _contentRunLogsStore;
        public ContentRunLogsManager(IServiceProvider serviceProvider, IContentRunLogsStore contentRunLogsStore) : base(serviceProvider, contentRunLogsStore)
        {
            _contentRunLogsStore = contentRunLogsStore;
        }

        public async Task<int> GetCountLogCensorAsync(UserLogFilter filter, Guid activityId)
        {
            return await _contentRunLogsStore.GetCountLogCensorAsync(filter, activityId);
        }
        public async Task<int> GetCountLogDownloadAsync(UserLogFilter filter)
        {
            return await _contentRunLogsStore.GetCountLogDownloadAsync(filter);
        }
        public async Task<int> GetCountLogRemoveAsync(UserLogFilter filter)
        {
            return await _contentRunLogsStore.GetCountLogRemoveAsync(filter);
        }
        public async Task<int> GetCountLogUploadAsync(UserLogFilter filter)
        {
            return await _contentRunLogsStore.GetCountLogUploadAsync(filter);
        }
        public async Task<int> GetCountLogBroadCastAsync(UserLogFilter filter, Guid activityId)
        {
            return await _contentRunLogsStore.GetCountLogBroadCastAsync(filter, activityId);
        }

        public async Task<IEnumerable<UserLogViewModel>> GetLogCensorAsync(UserLogFilter filter, Guid activityId)
        {
            return await _contentRunLogsStore.GetLogCensorAsync(filter, activityId);
        }
        public async Task<IEnumerable<UserLogViewModel>> GetLogDownloadAsync(UserLogFilter filter)
        {
            return await _contentRunLogsStore.GetLogDownloadAsync(filter);
        }
        public async Task<IEnumerable<UserLogViewModel>> GetLogRemoveAsync(UserLogFilter filter)
        {
            return await _contentRunLogsStore.GetLogRemoveAsync(filter);
        }
        public async Task<IEnumerable<UserLogViewModel>> GetLogUploadAsync(UserLogFilter filter)
        {
            return await _contentRunLogsStore.GetLogUploadAsync(filter);
        }
        public async Task<IEnumerable<UserLogViewModel>> GetLogBroadCastAsync(UserLogFilter filter, Guid activityId)
        {
            return await _contentRunLogsStore.GetLogBroadCastAsync(filter,activityId);
        }

        public override async Task<IQueryable<ContentRunLogs>> QueryAsync(string filterText = null, bool includeDisabled = false)
        {
            return (await Store.Query().AuthorizeAsync(ResourceAuthorization, Operations.Read))
                .Where(a => (string.IsNullOrEmpty(filterText) || a.Issuer.Contains(filterText) || a.Content.Description.Contains(filterText)
                || a.Channel.Contains(filterText)
                ))
                ;
        }

        public async Task<IEnumerable<UserLogViewModel>> GetLogActivityRunningAsync(UserLogFilter filter, List<Guid> activityIds)
        {
            return await _contentRunLogsStore.GetLogActivityRunningAsync(filter, activityIds);
        }
        public async Task<int> GetCountLogActivityRunningAsync(UserLogFilter filter, List<Guid> activityIds)
        {
            return await _contentRunLogsStore.GetCountLogActivityRunningAsync(filter, activityIds);
        }
    }
}
