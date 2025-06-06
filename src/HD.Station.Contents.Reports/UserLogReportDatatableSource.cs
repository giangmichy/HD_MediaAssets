using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HD.Station.Contents.Manager.Managers;
using HD.Station.Contents.Reports.Models;
using HD.Station.MediaAssets;
using HD.Station.Reports;
using HD.Station.Reports.Aggregates;
using HD.Station.Reports.Services;
using HD.Station.Reports.Services.Models;
using Kendo.Mvc.UI;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HD.Station.Contents.Reports
{
    /// <summary>
    /// Default datasource for <see cref="UserLogReport"/>
    /// </summary>
    public class UserLogReportDatatableSource : IDatatableSource, ITemplateDatatableSource
    {
        private readonly IReportTemplateRepository _templateRepository;
        private IContentsManager _contentManager;
        private IOptionsSnapshot<ContentOptions> _contentOptions;
        private IOptionsSnapshot<AssetOptions> _assetOptions;
        private IContentRunLogsManager _contentRunLogsManager;
        private IProgrammeManager _programmeManager;
        private IChannelManager _channelManager;
        private IProgrammeGroupManager _programmeGroupManager;
        private readonly IStringLocalizer _localizer;
        public virtual string Name => "Default";


        public UserLogReportDatatableSource(
               IReportTemplateRepository templateRepository,
            IContentsManager contentManager,
            IOptionsSnapshot<ContentOptions> optionsSnapshot,
            IOptionsSnapshot<AssetOptions> assetOption,
            IContentRunLogsManager contentRunLogsManager,
            IProgrammeManager programmeManager,
            IChannelManager channelManager,
            IProgrammeGroupManager programmeGroupManager,
            IStringLocalizer<UserLogReportDatatableSource> localizer
            )
        {
            _templateRepository = templateRepository;
            _contentManager = contentManager;
            _contentOptions = optionsSnapshot;
            _contentRunLogsManager = contentRunLogsManager;
            _assetOptions = assetOption;
            _programmeManager = programmeManager;
            _channelManager = channelManager;
            _programmeGroupManager = programmeGroupManager;
            _localizer = localizer;
        }

        public bool DynamicColumnSupported => true;
        public virtual Task<IEnumerable<Column>> GetAvailableColumnsAsync(CancellationToken token)
        {
            return Task.FromResult(Array.Empty<Column>().AsEnumerable());
        }

        public Task<Report> CreateAsync(Report report, CancellationToken token) => throw new NotImplementedException();
        public Task UpdateAsync(Report report, CancellationToken token) => throw new NotImplementedException();

        public Task InsertItemAsync(Guid reportId, Guid correlationId, int index, JObject data, CancellationToken token)
            => throw new NotImplementedException();

        public Task UpdateItemsAsync(Guid reportId, Guid templateId, Dictionary<Guid, Dictionary<string, object>> changes, CancellationToken token)
           => throw new NotImplementedException();

        public Task DeleteByIdsAsync(Guid reportId, Guid[] ids, CancellationToken token)
            => throw new NotImplementedException();


        public Task<IEnumerable<Entity>> GetSampleItemsAsync(CancellationToken token)
        {
            return Task.FromResult(new List<ReportItem> {
                new ReportItem(Guid.Empty, Guid.NewGuid(), 0, new { ContentName = "Content 1", ProgrammeName = "Tin ngắn", Duration = 12000, CostValue = "15000"}),
                new ReportItem(Guid.Empty, Guid.NewGuid(), 1, new { ContentName = "Content 2", ProgrammeName = "Tin Ngắn", Duration = 11000, CostValue = "15000"}),
                new ReportItem(Guid.Empty, Guid.NewGuid(), 2, new { ContentName = "Content3", ProgrammeName = "Tin thời sự", Duration = 11000, CostValue = "15000"}),
            }.AsEnumerable<Entity>());
        }

        public async Task<IQueryable<Entity>> QueryDataItemsAsync(Guid reportId, Guid tempalteId, ReportFilter filter, CancellationToken token)
        {
            //get UserLogFilter
            UserLogFilter userLogFilter = new UserLogFilter();
            if (filter.Filters.Count > 0)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.Key == "UserLogFilter" && !string.IsNullOrEmpty(f.Value))
                    {
                        userLogFilter = JsonConvert.DeserializeObject<UserLogFilter>(f.Value);
                    }
                }
            }
            var result = new List<UserLogItemViewModel>();



            switch (userLogFilter.Action)
            {

                case var action when action == HistoryAction.Download.IntValue():
                    {

                        result = (await _contentRunLogsManager.GetLogDownloadAsync(userLogFilter)).OrderByDescending(a => a.Date)
                            .Select(a => new UserLogItemViewModel(a))
                                .ToList();

                    }
                    break;
                case var action when action == HistoryAction.Removed.IntValue():
                    {
                        result = (await _contentRunLogsManager.GetLogRemoveAsync(userLogFilter)).OrderByDescending(a => a.Date)
                             .Select(a => new UserLogItemViewModel(a))
                                    .ToList();
                    }
                    break;
                case var action when action == HistoryAction.Upload.IntValue():
                    {
                        var activityIds = _contentOptions.Value.UserLogOptions.UploadActivityIds?.ToList() ?? new List<Guid>();
                        result = (await _contentRunLogsManager.GetLogActivityRunningAsync(userLogFilter,activityIds)).OrderByDescending(a => a.Date)
                             .Select(a => new UserLogItemViewModel(a))
                                    .ToList();
                    }
                    break;
                case var action when action == HistoryAction.BroadCast.IntValue():
                    {
                        var activityId = _contentOptions.Value.UserLogOptions.BroadCastActivityId;
                        result = (await _contentRunLogsManager.GetLogBroadCastAsync(userLogFilter, activityId)).OrderByDescending(a => a.Date)
                             .Select(a => new UserLogItemViewModel(a))
                                    .ToList();
                    }
                    break;
                default:
                    {
                        var activityId = _contentOptions.Value.UserLogOptions.FilterCensors.FirstOrDefault(a => a.IntValue == userLogFilter.Action)?.ActivityId ?? Guid.Empty;
                        result = (await _contentRunLogsManager.GetLogCensorAsync(userLogFilter, activityId)).OrderByDescending(a => a.Date)
                             .Select(a => new UserLogItemViewModel(a))
                                    .ToList();
                    }
                    break;

            }
            // init OrderNumber result int ++
            result.ForEach(a => a.OrderNumber = result.IndexOf(a) + 1);
            return result.AsQueryable();
            
        }
        public async Task<int> GetNumberItemsAsync(Guid reportId, Guid templateId, ReportFilter filter, CancellationToken token)
        {
            UserLogFilter userLogFilter = new UserLogFilter();
            if (filter.Filters.Count > 0)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.Key == "UserLogFilter" && !string.IsNullOrEmpty(f.Value))
                    {
                        userLogFilter = JsonConvert.DeserializeObject<UserLogFilter>(f.Value);
                    }
                }
            }
            var result = 0;



            switch (userLogFilter.Action)
            {

                case var action when action == HistoryAction.Download.IntValue():
                    {

                        result = (await _contentRunLogsManager.GetCountLogDownloadAsync(userLogFilter));

                    }
                    break;
                case var action when action == HistoryAction.BroadCast.IntValue():
                    {
                        var activityId = _contentOptions.Value.UserLogOptions.BroadCastActivityId;
                        result = (await _contentRunLogsManager.GetCountLogBroadCastAsync(userLogFilter, activityId));
                    }
                    break;
               
                case var action when action == HistoryAction.Removed.IntValue():
                    {
                        result = (await _contentRunLogsManager.GetCountLogRemoveAsync(userLogFilter));
                    }
                    break;
                case var action when action == HistoryAction.Upload.IntValue():
                    {
                        var activityIds = _contentOptions.Value.UserLogOptions.UploadActivityIds?.ToList() ?? new List<Guid>();
                        result = (await _contentRunLogsManager.GetCountLogActivityRunningAsync(userLogFilter,activityIds));
                    }
                    break;
                default:
                    {
                        var activityId = _contentOptions.Value.UserLogOptions.FilterCensors.FirstOrDefault(a => a.IntValue == userLogFilter.Action)?.ActivityId ?? Guid.Empty;
                        result = (await _contentRunLogsManager.GetCountLogCensorAsync(userLogFilter, activityId));
                    }
                    break;

            }
            return result;
        }

        public async Task<Report> GetAsync(Guid reportId, Guid templateId, ReportFilter filter, CancellationToken token)
        {
            UserLogFilter userLogFilter = new UserLogFilter();
            if (filter.Filters.Count > 0)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.Key == "UserLogFilter" && !string.IsNullOrEmpty(f.Value))
                    {
                        userLogFilter = JsonConvert.DeserializeObject<UserLogFilter>(f.Value);
                    }
                }
            }
            var data = new JObject();
            data["Users"] = userLogFilter.Users != null ? string.Join(", ", userLogFilter.Users) : null;
            data["FromDate"] = userLogFilter.FromDate?.ToString("dd/MM/yyyy");
            data["ToDate"] = userLogFilter.ToDate?.ToString("dd/MM/yyyy");
            data["Month"] = userLogFilter.FromDate?.ToString("MM.yyyy");
            var actionName = "";
                switch (userLogFilter.Action)
            {

                case var action when action == HistoryAction.Download.IntValue():
                    {

                        actionName = _localizer[HistoryAction.Download.StringValue()].Value;

                    }
                    break;
                case var action when action == HistoryAction.BroadCast.IntValue():
                    {
                        actionName = _localizer[HistoryAction.BroadCast.StringValue()].Value;
                    }
                    break;

                case var action when action == HistoryAction.Removed.IntValue():
                    {
                        actionName = _localizer[HistoryAction.Removed.StringValue()].Value;
                    }
                    break;
                case var action when action == HistoryAction.Upload.IntValue():
                    {
                        actionName = _localizer[HistoryAction.Upload.StringValue()].Value;
                    }
                    break;
                default:
                    {
                        var activity = _contentOptions.Value.UserLogOptions.FilterCensors.FirstOrDefault(a => a.IntValue == userLogFilter.Action);
                        actionName = activity?.Name;
                    }
                    break;

            }
            data["Action"] = actionName;
            data["DateTime"] = userLogFilter.FromDate?.ToString("dd/MM/yyyy") + " - " + userLogFilter.ToDate?.ToString("dd/MM/yyyy");
            data["Copyright"] = userLogFilter.Copyright == null ? _localizer["All"].Value : _localizer[userLogFilter.Copyright.ToString()].Value;

            if (userLogFilter.ProgrammeIds != null)
            {
                var programmes = (await _programmeManager.QueryAsync()).Where(a => userLogFilter.ProgrammeIds.Contains(a.Id)).ToList();
                data["Programmes"] = string.Join(", ", programmes.Select(a => a.Name));
            }
            if (userLogFilter.ProgrammeGroupIds != null)
            {
                var programmes = (await _programmeGroupManager.QueryAsync()).Where(a => userLogFilter.ProgrammeGroupIds.Contains(a.Id)).ToList();
                data["ProgrammeGroups"] = string.Join(", ", programmes.Select(a => a.Name));
            }
            if (userLogFilter.ChannelIds != null)
            {
                var channels = (await _channelManager.GetAllAsync()).Where(a => userLogFilter.ChannelIds.Contains(a.Id)).ToList();
                data["Channels"] = string.Join(", ", channels.Select(a => a.Name));
                data["ChannelName"] = channels.FirstOrDefault()?.Description.ToUpper();
            }

            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template != null)
            {
                var mappedCells = template.GetMappedCells();
                if (mappedCells != null)
                {
                    foreach (var cell in mappedCells)
                    {

                        data[$"${cell.Key}"] = cell.Value;

                    }
                }
            }

            return 
                new Report(
                        reportId,
                        "Report User Log",
                        "Report User Log",
                        userLogFilter.FromDate,
                        userLogFilter.ToDate,
                        string.Join(",",userLogFilter.Users ?? new List<string>()),
                        templateId,
                        data
                        );
        }

        public async Task<IEnumerable<Entity>> GetTemplateItemsAsync(Guid id, Guid? correlationId, CancellationToken token)
        {
            return correlationId == null
                ? await GetSampleItemsAsync(token)
                : await _templateRepository.GetTemplateItemsAsync(id, token);
        }


        public Task UpdateTemplateItemsAsync(Guid id, Guid? correlationId, Dictionary<Guid, Dictionary<string, object>> changes, CancellationToken token)
            => _templateRepository.UpdateItemsAsync(id, changes, token);
        public Task<IQueryable<Entity>> QueryDataItemsWithIdsAsync(List<Guid> ids, Guid templateId, ReportFilter filter, CancellationToken token) => throw new NotImplementedException();


    }
}
