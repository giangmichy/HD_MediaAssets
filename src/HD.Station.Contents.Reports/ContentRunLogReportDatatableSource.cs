using HD.Station.Contents.Reports.Models;
using HD.Station.MediaAssets;
using HD.Station.Reports;
using HD.Station.Reports.Aggregates;
using HD.Station.Reports.Services;
using HD.Station.Reports.Services.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace HD.Station.Contents.Reports
{
    /// <summary>
    /// Default datasource for <see cref="ContentRunLogReport"/>
    /// </summary>
    public class ContentRunLogReportDatatableSource : IDatatableSource, ITemplateDatatableSource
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


        public ContentRunLogReportDatatableSource(
               IReportTemplateRepository templateRepository,
            IContentsManager contentManager,
            IOptionsSnapshot<ContentOptions> optionsSnapshot,
            IOptionsSnapshot<AssetOptions> assetOption,
            IContentRunLogsManager contentRunLogsManager,
            IProgrammeManager programmeManager,
            IChannelManager channelManager,
            IProgrammeGroupManager programmeGroupManager,
            IStringLocalizer<ContentRunLogReportDatatableSource> localizer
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
            ContentRunLogFilter userLogFilter = new ContentRunLogFilter();
            if (filter.Filters.Count > 0)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.Key == "ContentRunLogFilter" && !string.IsNullOrEmpty(f.Value))
                    {
                        userLogFilter = JsonConvert.DeserializeObject<ContentRunLogFilter>(f.Value);
                    }
                }
            }
            var result = new List<ContentRunLogItemViewModel>();

            var excludeProgrammmeIds = _contentOptions.Value.ReportRunLogExcludeProgrammeIds?.ToList() ?? new List<Guid>();

            if (!userLogFilter.FromDate.HasValue)
            {
                userLogFilter.FromDate = new DateTime(DateTimeOffset.Now.Year, DateTimeOffset.Now.Month, 1).AddMonths(-1);

            }
            if (!userLogFilter.ToDate.HasValue)
            {
                userLogFilter.ToDate = userLogFilter.FromDate.Value.AddMonths(1).AddDays(-1);

            }
            var query = (await _contentRunLogsManager.QueryAsync())
.Include(a => a.Content)
    .ThenInclude(a => a.Programme)
.Include(a => a.Content)
    .ThenInclude(a => a.Group)
.Where(a => a.DateTime < userLogFilter.ToDate.Value.AddDays(1))
 .Where(a => userLogFilter.DepartmentIds == null || userLogFilter.DepartmentIds.Count() == 0 || (a.Content.OUId.HasValue && userLogFilter.DepartmentIds.Contains(a.Content.OUId.Value)))
 .Where(a => excludeProgrammmeIds == null || excludeProgrammmeIds.Count() == 0
 || !a.Content.Programme.ProgrammeGroupId.HasValue || !excludeProgrammmeIds.Contains(a.Content.Programme.ProgrammeGroupId.Value))
 .Where(a => ((userLogFilter.ProgrammeGroupIds == null || userLogFilter.ProgrammeGroupIds.Count() == 0) && (userLogFilter.ProgrammeIds == null || userLogFilter.ProgrammeIds.Count() == 0)) ||
     ((userLogFilter.ProgrammeGroupIds != null && a.Content.Programme.ProgrammeGroupId.HasValue && userLogFilter.ProgrammeGroupIds.Contains(a.Content.Programme.ProgrammeGroupId.Value)))
     || (userLogFilter.ProgrammeIds != null && userLogFilter.ProgrammeIds.Contains(a.Content.ProgrammeId)))
;


            // Left join to identify ContentIds with DateTime < filter.FromDate
            var exclusionQuery = (await _contentRunLogsManager.QueryAsync())
                .Where(a => a.DateTime < userLogFilter.FromDate)
                .Select(a => a.ContentId)
                .Distinct();

            result = (await query
                .GroupJoin(exclusionQuery,
                    log => log.ContentId,
                    excl => excl,
                    (log, excl) => new { Log = log, Excl = excl })
                .Where(x => !x.Excl.Any()) // Exclude ContentIds that have matches in exclusionQuery
                .Select(x => x.Log)
                .ToListAsync())
                .GroupBy(a => a.ContentId)
                .Select(g => g.OrderBy(a => a.DateTime).First())
                .Select(a => new ContentRunLogItemViewModel
                {
                    ContentName = a.Content.Name,
                    ProgrammeName = a.Content.Programme != null ? a.Content.Programme.Name : "",
                    BroadcastDate = a.DateTime,
                    Code = a.Code,
                    DepartmentName = a.Content.Group != null ? a.Content.Group.Name : "",
                    BroadcastDateStr = a.DateTime.ToString("HH:mm dd/MM/yyyy"),
                    PercentMaterials = a.Content["Percent_materials"]?.ToString(),

                })
                .OrderBy(a => a.BroadcastDate).ToList();


            // init OrderNumber result int ++
            result.ForEach(a => a.OrderNumber = result.IndexOf(a) + 1);
            return result.AsQueryable();
            
        }
        public async Task<int> GetNumberItemsAsync(Guid reportId, Guid templateId, ReportFilter filter, CancellationToken token)
        {
            ContentRunLogFilter userLogFilter = new ContentRunLogFilter();
            if (filter.Filters.Count > 0)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.Key == "ContentRunLogFilter" && !string.IsNullOrEmpty(f.Value))
                    {
                        userLogFilter = JsonConvert.DeserializeObject<ContentRunLogFilter>(f.Value);
                    }
                }
            }
            var result = 0;

            var excludeProgrammmeIds = _contentOptions.Value.ReportRunLogExcludeProgrammeIds?.ToList() ?? new List<Guid>();

            if (!userLogFilter.FromDate.HasValue)
            {
                userLogFilter.FromDate = new DateTime(DateTimeOffset.Now.Year, DateTimeOffset.Now.Month, 1).AddMonths(-1);

            }
            if (!userLogFilter.ToDate.HasValue)
            {
                userLogFilter.ToDate = userLogFilter.FromDate.Value.AddMonths(1).AddDays(-1);

            }
            var query = (await _contentRunLogsManager.QueryAsync())
.Include(a => a.Content)
    .ThenInclude(a => a.Programme)
.Include(a => a.Content)
    .ThenInclude(a => a.Group)
.Where(a => a.DateTime < userLogFilter.ToDate.Value.AddDays(1))
 .Where(a => userLogFilter.DepartmentIds == null || userLogFilter.DepartmentIds.Count() == 0 || (a.Content.OUId.HasValue && userLogFilter.DepartmentIds.Contains(a.Content.OUId.Value)))
 .Where(a => excludeProgrammmeIds == null || excludeProgrammmeIds.Count() == 0
 || !a.Content.Programme.ProgrammeGroupId.HasValue || !excludeProgrammmeIds.Contains(a.Content.Programme.ProgrammeGroupId.Value))
 .Where(a => ((userLogFilter.ProgrammeGroupIds == null || userLogFilter.ProgrammeGroupIds.Count() == 0) && (userLogFilter.ProgrammeIds == null || userLogFilter.ProgrammeIds.Count() == 0)) ||
     ((userLogFilter.ProgrammeGroupIds != null && a.Content.Programme.ProgrammeGroupId.HasValue && userLogFilter.ProgrammeGroupIds.Contains(a.Content.Programme.ProgrammeGroupId.Value)))
     || (userLogFilter.ProgrammeIds != null && userLogFilter.ProgrammeIds.Contains(a.Content.ProgrammeId)))
;


            // Left join to identify ContentIds with DateTime < filter.FromDate
            var exclusionQuery = (await _contentRunLogsManager.QueryAsync())
                .Where(a => a.DateTime < userLogFilter.FromDate)
                .Select(a => a.ContentId)
                .Distinct();

             result = (await query
                .GroupJoin(exclusionQuery,
                    log => log.ContentId,
                    excl => excl,
                    (log, excl) => new { Log = log, Excl = excl })
                .Where(x => !x.Excl.Any()) // Exclude ContentIds that have matches in exclusionQuery
                .Select(x => x.Log)
                .ToListAsync())
                .GroupBy(a => a.ContentId)
                .Select(g => g.OrderBy(a => a.DateTime).First()).Count();


            return result;
        }

        public async Task<Report> GetAsync(Guid reportId, Guid templateId, ReportFilter filter, CancellationToken token)
        {
            ContentRunLogFilter userLogFilter = new ContentRunLogFilter();
            if (filter.Filters.Count > 0)
            {
                foreach (var f in filter.Filters)
                {
                    if (f.Key == "ContentRunLogFilter" && !string.IsNullOrEmpty(f.Value))
                    {
                        userLogFilter = JsonConvert.DeserializeObject<ContentRunLogFilter>(f.Value);
                    }
                }
            }
            var data = new JObject();
        
            data["FromDate"] = userLogFilter.FromDate?.ToString("dd/MM/yyyy");
            data["ToDate"] = userLogFilter.ToDate?.ToString("dd/MM/yyyy");
            data["Month"] = userLogFilter.FromDate?.ToString("MM/yyyy");
            data["NowDate"] = DateTimeOffset.Now.ToString("dd");
            data["NowMonth"] = DateTimeOffset.Now.ToString("MM");
            data["NowYear"] = DateTimeOffset.Now.ToString("yyyy");

            data["DateTime"] = userLogFilter.FromDate?.ToString("dd/MM/yyyy") + " - " + userLogFilter.ToDate?.ToString("dd/MM/yyyy");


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
                        "Report Content Run Log",
                        "Report Content Run Log",
                        userLogFilter.FromDate,
                        userLogFilter.ToDate,
                        null,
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
