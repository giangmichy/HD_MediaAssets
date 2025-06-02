using HD.Station.Contents.Data;


namespace HD.Station.Contents
{
    public interface IContentRunLogsManager : IManager<ContentRunLogs, Guid>
    {
        Task<IEnumerable<UserLogViewModel>> GetLogDownloadAsync(UserLogFilter filter);
        Task<IEnumerable<UserLogViewModel>> GetLogUploadAsync(UserLogFilter filter);
        Task<IEnumerable<UserLogViewModel>> GetLogCensorAsync(UserLogFilter filter, Guid activityId);
        Task<IEnumerable<UserLogViewModel>> GetLogRemoveAsync(UserLogFilter filter);
        Task<IEnumerable<UserLogViewModel>> GetLogBroadCastAsync(UserLogFilter filter, Guid activityId);
        Task<IEnumerable<UserLogViewModel>> GetLogActivityRunningAsync(UserLogFilter filter, List<Guid> activityIds);

        Task<int> GetCountLogDownloadAsync(UserLogFilter filter);
        Task<int> GetCountLogUploadAsync(UserLogFilter filter);
        Task<int> GetCountLogCensorAsync(UserLogFilter filter, Guid activityId);
        Task<int> GetCountLogRemoveAsync(UserLogFilter filter);
        Task<int> GetCountLogBroadCastAsync(UserLogFilter filter, Guid activityId);
        Task<int> GetCountLogActivityRunningAsync(UserLogFilter filter, List<Guid> activityIds);
    }

}
