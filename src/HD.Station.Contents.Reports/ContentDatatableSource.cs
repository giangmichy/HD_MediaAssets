using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Data;
using HD.Station.Contents.Manager;
using HD.Station.Contents.Reports.Models;
using HD.Station.Contents.Stores;
using HD.Station.HumanResource;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.Station.Reports;
using HD.Station.Reports.Aggregates;
using HD.Station.Reports.Services;
using HD.Station.Reports.Services.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Entity = HD.Station.Reports.Entity;

namespace HD.Station.Contents.Reports
{
    public class ContentDatatableSource : IDatatableSource, ITemplateDatatableSource
    {
        private readonly IReportTemplateRepository _templateRepository;
        private IContentsManager _contentManager;
        private IOptionsSnapshot<ContentOptions> _optionsSnapshot;
        private IOptionsSnapshot<AssetOptions> _assetOptions;
        private IAssetStore _assetStore;
        public string Name => "Default";
        public bool DynamicColumnSupported => true;

        public ContentDatatableSource(
            IReportTemplateRepository templateRepository,
            IContentsManager contentManager,
            IOptionsSnapshot<ContentOptions> optionsSnapshot,
            IOptionsSnapshot<AssetOptions> assetOptions,
            IAssetStore assetStore,
            IMediaAssetService mediaAssetService)
        {
            _templateRepository = templateRepository;
            _contentManager = contentManager;
            _optionsSnapshot = optionsSnapshot;
            _assetOptions = assetOptions;
            _assetStore = assetStore;

        }
    
        public Task<Report> CreateAsync(Report report, CancellationToken token) => throw new NotImplementedException();
        public Task DeleteByIdsAsync(Guid reportId, Guid[] ids, CancellationToken token) => throw new NotImplementedException();
        public async Task<Report> GetAsync(Guid reportId,Guid templateId , ReportFilter filter, CancellationToken token)
        {
            //return null;
            var (state,content) = await _contentManager.ReadByIdAsync(reportId);

            var prop = new JObject
            {
                //["Code"] = content.Code,
                //["Name"] = content.Name,
                //["CreatedUser"] = content.CreatedUser,
                //["RunCount"] = content.RunCount,
                //["BroadcastDate"] = string.Format("{0:dd/MM/yyyy}", content.BroadcastDate),
                //["Duration"] = DurationToTimecode(content.Duration) ?? "00:00:00:00",
                //["SummaryVI"] = content.Episode?.SummaryVI,
                //["SummaryEN"] = content.Episode?.SummaryEN,
            };

            //var propContent = JsonConvert.DeserializeObject<JObject>(content.SerializedProperties);
            //foreach (var p in propContent.Properties())
            //{
            //    if (prop[p.Name] == null) prop[p.Name] = p.Value;
            //}
            //if (content.Episode != null)
            //{
            //    var propContentEpisode = JsonConvert.DeserializeObject<JObject>(content.Episode.SerializedProperties);
            //    foreach (var p in propContentEpisode.Properties())
            //    {
            //        if (prop[p.Name] == null) prop[p.Name] = p.Value;
            //    }
            //}

            //if (filter.Filters.Count > 0)
            //{
            //    foreach (var f in filter.Filters)
            //    {
            //        prop[f.Key] = f.Value;
            //    }
            //}

            var template = await _templateRepository.GetByIdAsync(templateId);
            if (template != null)
            {
                var mappedCells = template.GetMappedCells();
                if (mappedCells != null)
                {
                    foreach (var cell in mappedCells)
                    {

                        prop[$"${cell.Key}"] = cell.Value;

                    }
                }
            }
            return content == null ? null
                : new Report(
                    content.Id,
                    content.Name,
                    content.Name,
                     content.CreatedDate,
                    content.CreatedDate,
                    content.CreatedUser,
                    _optionsSnapshot.Value.DefaultReportTemplateId,
                    prop);

        }
        public Task<IEnumerable<Column>> GetAvailableColumnsAsync(CancellationToken token)
        {
            return Task.FromResult(Array.Empty<Column>().AsEnumerable());
        }

        public Task<IEnumerable<Entity>> GetSampleItemsAsync(CancellationToken token)
        {
            return Task.FromResult(new List<ReportItem> {
                new ReportItem(Guid.Empty, Guid.NewGuid(), 0, new { ContentName = "Kịch bản", EmployeeName = "Nhân viên 1", JobTitleName = "Biên tập, xử lý phim truyện ", Royalties = 12000, Ratio = 1.2}),
                new ReportItem(Guid.Empty, Guid.NewGuid(), 1, new { ContentName = "Kỹ thuật SXCT", EmployeeName = "Nhân viên 2", JobTitleName = "Dựng", Royalties = 11000, Ratio = 0.9}),
                new ReportItem(Guid.Empty, Guid.NewGuid(), 2, new { ContentName = "Quay phim", EmployeeName = "Nhân viên 3", JobTitleName = "Phóng viên", Royalties = 11000, Ratio = 1.5}),
            }.AsEnumerable<Entity>());
        }

      
        public Task<int> GetNumberItemsAsync(Guid reportId, Guid templateId, ReportFilter filter, CancellationToken token) => throw new NotImplementedException();
        public async Task<IEnumerable<Entity>> GetTemplateItemsAsync(Guid id, Guid? correlationId, CancellationToken token)
        {
            return correlationId == null
                ? await GetSampleItemsAsync(token)
                : await _templateRepository.GetTemplateItemsAsync(id, token);
        }
        public Task InsertItemAsync(Guid reportId, Guid correlationId, int index, JObject data, CancellationToken token) => throw new NotImplementedException();
        public async Task<IQueryable<Entity>> QueryDataItemsAsync(Guid reportId, Guid templateId, ReportFilter filter, CancellationToken token) => throw new NotImplementedException();
        public Task UpdateAsync(Report report, CancellationToken token) => throw new NotImplementedException();
        public Task UpdateItemsAsync(Guid reportId, Guid templateId, Dictionary<Guid, Dictionary<string, object>> changes, CancellationToken token) => throw new NotImplementedException();
        public Task UpdateTemplateItemsAsync(Guid id, Guid? correlationId, Dictionary<Guid, Dictionary<string, object>> changes, CancellationToken token) => throw new NotImplementedException();
        public async Task<IQueryable<Station.Reports.Entity>> QueryDataItemsWithIdsAsync(List<Guid> ids, Guid templateId, ReportFilter filter, CancellationToken token)
        {
            var result = new List<ContentItemViewModel>();
            if (ids != null)
            {
                var orderNumber = 0;
                foreach (var id in ids)
                {
                    orderNumber++;
                    var item = await( await _contentManager.QueryAsync()).Include(a => a.Episode).Include(a => a.Programme).Where(a => a.Id == id).FirstOrDefaultAsync();
                    if (item != null)
                    {
                        var prop = new JObject();
                        var reportItem = new ContentItemViewModel(item)
                        {
                            Duration =  DurationToTimecode(item.Duration) ?? "00:00:00:00",
                            OrderNumber = orderNumber,
                            SerializedProperties = item.SerializedProperties
                        };

                        var propContent = JsonConvert.DeserializeObject<JObject>(item.SerializedProperties);
                        foreach (var p in propContent.Properties())
                        {
                            if (prop[p.Name] == null)
                            {
                                if (p.Value.HasValues)
                                {
                                    prop[p.Name] = string.Join(", ", p.Value.AsEnumerable());
                                }
                                else
                                {
                                    prop[p.Name] = p.Value;
                                }
                            }
                        }
                        if (item.Episode != null)
                        {
                            var propContentEpisode = JsonConvert.DeserializeObject<JObject>(item.Episode.SerializedProperties);
                            foreach (var p in propContentEpisode.Properties())
                            {
                                if (prop[p.Name] == null)
                                {
                                    if (p.Value.HasValues)
                                    {
                                        prop[p.Name] = string.Join(", ", p.Value.AsEnumerable());
                                    }
                                    else
                                    {
                                        prop[p.Name] = p.Value;
                                    }
                                }
                            }
                        }
                        reportItem.SerializedProperties = JsonConvert.SerializeObject(prop, Formatting.Indented);

                        var assetTypeImages = _assetOptions.Value.AssetTypes.ImageTypes?.ToList() ?? new List<Guid>();
                        var assetTypeRAW = _assetOptions.Value.AssetTypes.Raw;
                        var assetImageCount = _assetStore.Query().Where(a => a.ContentId == id)
                            .Where(a => a.AssetTypeId.HasValue && assetTypeImages.Contains(a.AssetTypeId.Value))
                            .Where(a => a.Status == MediaStatus.Removed)
                            .Count();

                        var assetRAWCount = _assetStore.Query().Where(a => a.ContentId == id)
                           .Where(a => a.AssetTypeId.HasValue && assetTypeRAW == a.AssetTypeId)
                           .Where(a => a.Status == MediaStatus.Removed)
                           .Count();

                        reportItem.CountAssetImage = assetImageCount;
                        reportItem.CountAssetRAW = assetRAWCount;

                        result.Add(reportItem);
                    }

                }
            }

            return result.AsQueryable();
        }
        private string DurationToTimecode(double duration)
        {
            var span1 = TimeSpan.FromMilliseconds(duration);
            var tc = string.Format("{0:D2}:{1:D2}:{2:D2}", span1.Hours, span1.Minutes, span1.Seconds);
            return tc;
        }

        //Task<IEnumerable<Station.Reports.Entity>> ITemplateDatatableSource.GetTemplateItemsAsync(Guid id, Guid? correlationId, CancellationToken token) => throw new NotImplementedException();
        //Task<IEnumerable<Station.Reports.Entity>> IReportSource.GetSampleItemsAsync(CancellationToken token) => throw new NotImplementedException();
        //Task<IQueryable<Station.Reports.Entity>> IReportSource.QueryDataItemsAsync(Guid reportId, Guid templateId, ReportFilter filter, CancellationToken token) => throw new NotImplementedException();
    }
}
