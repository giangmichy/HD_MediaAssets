using System.Linq;
using HD.Station.Archive;
using HD.Station.Contents.Features.MAM.Contents.Models;
using HD.Station.Contents.Features.MAM.Models;
using HD.Station.Contents.Features.MAM.Shared;
using HD.Station.Contents.Models;
using HD.Station.Contents.SqlServer.Stores;
using HD.Station.Contents.Stores;
using HD.Station.HumanResource;
using HD.Station.Jobs;
using HD.Station.MediaAssets;
using HD.Station.Security;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
namespace HD.Station.Contents.Features.MAM.Archive
{
    public class ArchiveController : Controller
    {
        private readonly IAssetStore _assetStore;
        private readonly IContentActiveAssetStore _activeAssetStore;
        private readonly IContentsManager _contentManager;
        private readonly IContentStore _contentStore;

        private readonly ICurrentUserAccessor _currentUserAccessor;
        private readonly ILogger _logger;
        private readonly IMediaAssetService _mediaAssetService;
        private IOptionsSnapshot<ContentOptions> _contentOptionsSnapshot;
        private ContentOptions Options => _contentOptionsSnapshot.Value;
        private readonly IProgrammeManager _programmeManager;
        private readonly IResourceAuthorizationService _resourceAuthorization;
        private readonly IStringLocalizer _localizer;
        private readonly IAssetTapeStatisticRepository _assetTapeStatisticRepository;
        private readonly IAssetLocatorStore _assetLocatorStore;
        private readonly IAssetTypeStore _assetTypeStore;
        private readonly ITapeRepository _tapeRepository;
        private readonly IStorageLocationStore _storageLocationStore;
        private readonly JobManager _jobManager;
        private readonly JobTemplateManager _templateManager;
        public ArchiveController(
            ILogger<ArchiveController> logger,
            IAssetStore assetStore,
            IContentActiveAssetStore contentActiveAssetStore,
            IContentsManager contentsManager,
            IContentStore contentStore,
            ICurrentUserAccessor currentUserAccessor,
            IMediaAssetService mediaAssetService,
            IOptionsSnapshot<ContentOptions> options,
            IProgrammeManager programmeManager,
            IStringLocalizer<ArchiveController> localizer,
            IAssetTapeStatisticRepository assetTapeStatisticRepository,
            IResourceAuthorizationService resourceAuthorizationService,
            IAssetLocatorStore assetLocatorStore,
            IServiceProvider serviceProvider,
            ITapeRepository tapeRepository,
            IAssetTypeStore assetTypeStore,
            IStorageLocationStore storageLocationStore

            )
        {
            _logger = logger;
            _assetStore = assetStore;
            _activeAssetStore = contentActiveAssetStore;
            _contentManager = contentsManager;
            _contentStore = contentStore;
            _currentUserAccessor = currentUserAccessor;
            _mediaAssetService = mediaAssetService;
            _contentOptionsSnapshot = options;
            _programmeManager = programmeManager;
            _resourceAuthorization = resourceAuthorizationService;
            _localizer = localizer;
            _assetTapeStatisticRepository = assetTapeStatisticRepository;
            _assetLocatorStore = assetLocatorStore;
            _tapeRepository = tapeRepository;
            _assetTypeStore = assetTypeStore;
            _storageLocationStore = storageLocationStore;
            _jobManager = serviceProvider.GetService<JobManager>(); ;
            _templateManager = serviceProvider.GetService<JobTemplateManager>(); ;

        }

        [HttpGet]
        public async Task<IActionResult> IndexAsync([FromServices] IChannelManager channelManager,
           [FromServices] IContentStore store,
           Guid? id = null, Guid? channelId = default(Guid?), Guid? contentTypeId = null, Guid? programmeGroupId = null, bool showDetail = true, bool isEmbeded = false)
        {

            ViewBag.Layout = isEmbeded ? "_EmbededLayout" : "_Layout";
            ViewBag.IsEmbeded = isEmbeded;
            ViewBag.ShowDetail = showDetail || !isEmbeded;

            ViewBag.UserName = User.GetName();
            ViewBag.ChannelId = channelId;
            ViewBag.ContentTypeId = contentTypeId;
            ViewBag.ProgrammeGroupId = programmeGroupId;


            //var channels = channelManager.GetAvailableChannelAsync();
            //ViewBag.Channels = channels;
            var model = new ContentArchiveIndexViewModel()
            {


            };
            var contentArchiveTemplateIds = Options?.JobTemplates?.ContentArchiveTemplateIds?.ToList() ?? new List<Guid>();
            var programmeArchiveTemplateIds = Options?.JobTemplates?.ProgrammeArchiveTemplateIds?.ToList() ?? new List<Guid>();
            if (_jobManager != null && _templateManager != null)
            {
                var contentArchiveTemplates = (await _templateManager.QueryAsync()).Where(a => contentArchiveTemplateIds.Contains(a.Id)).ToList();
                var programmeArchiveTemplates = (await _templateManager.QueryAsync()).Where(a => programmeArchiveTemplateIds.Contains(a.Id)).ToList();

                model.ContentArchiveTemplates = contentArchiveTemplates;
                model.ProgrammeArchiveTemplates = programmeArchiveTemplates;
            }

            return View(model);
        }



        [HttpPost]
        [Permission("Index")]
        public async Task<IActionResult> GetAllAssetForGridAsync([DataSourceRequest] DataSourceRequest request,
            ContentArchiveFilterModel model
            )
        {
            try
            {
                if (!model.EndDate.HasValue || !model.StartDate.HasValue)
                {
                    return Json(new DataSourceResult() { Data = null, Total = 0, Errors = _localizer["Start date and end date is required"] });
                }
                var contents = (await _contentManager.QueryAsync(model.SearchText)).Where(a => a.Status != MediaStatus.Removed)
                    .Where(a => model.ProgrammeIds == null || model.ProgrammeIds.Count() == 0 || model.ProgrammeIds.Contains(a.ProgrammeId))
                    ;

                DateTimeOffset? start = default;
                DateTimeOffset? end = default;

                if (model.StartDate.HasValue)
                {
                    start = model.StartDate.Value.Date;
                    end = start.Value.AddDays(1);
                }

                if (model.EndDate.HasValue)
                {
                    end = model.EndDate.Value.Date.AddDays(1);
                }
                if (start.HasValue)
                {
                    contents = contents.Where(c => c.BroadcastDate >= start);
                }
                if (end.HasValue)
                {
                    contents = contents.Where(c => c.BroadcastDate <= end);
                }
                //var episodes = (await _contentEpisodeManager.GetInfoContentEpisode());
                if (model.FilterProfile == ContentArchiveFilterProfile.HasFiles)
                {
                    var assetTypeIds = new List<Guid>();


                    assetTypeIds.AddRange(Options.AssetTypes.Production ?? new Guid[] { });
                    assetTypeIds.AddRange(Options.AssetTypes.Broadcast ?? new Guid[] { });
                    assetTypeIds.AddRange(Options.AssetTypes.Temporary ?? new Guid[] { });
                    assetTypeIds.AddRange(Options.AssetTypes.Distribution ?? new Guid[] { });
                    assetTypeIds.Add(Options.AssetTypes.Docs);


                    contents = _contentStore.FilterByAssetType(contents, assetTypeIds.Where(t => t != Guid.Empty).Distinct().ToArray(), null);
                }

                //if (model.ProgrammeGroupId.HasValue)
                //{
                //    var programmes = _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.List, model.ProgrammeGroupId).Result
                //    .Where(p => !p.Disabled)
                //    .Where(p => !model.ChannelId.HasValue || p.ProgrammeChannels.Any(pc => pc.ChannelId == model.ChannelId.Value));
                //    var programmeIds = programmes.Select(a => a.Id);
                //    contents = contents.Where(m => programmeIds.Contains(m.ProgrammeId));
                //}

                var vm = from c in contents
                             //join ce in episodes on c.Id equals ce.Id into temp
                             //from e in temp.DefaultIfEmpty()
                         join cp in await _programmeManager.QueryAsync() on c.ProgrammeId equals cp.Id into cpjoin
                         from p in cpjoin.DefaultIfEmpty()
                         select new ContentArchiveVM
                         {
                             Id = c.Id,
                             Name = c.Name,
                             Code = c.Code,
                             Description = c.Description,
                             ContentTypeId = c.ContentTypeId,
                             ContentTypeName = c.ContentType.Name ?? "",
                             ProgrammeName = p.Name ?? "",
                             ProgrammeId = c.ProgrammeId,
                             Archived = c.Archived,
                             Duration = c.Duration,
                             Status = c.Status,
                             Revision = c.Revision,
                             CreatedUser = c.CreatedUser,
                             ModifiedUser = c.ModifiedUser,
                             CreatedDate = c.CreatedDate,
                             BroadcastDate = c.BroadcastDate,
                             OUId = c.OUId,
                             Group = c.Group,
                             RemovedUser = c.RemovedUser,
                             RemovedDate = c.RemovedDate,
                             ContentEpisode = c.Episode,
                             SerializedProperties = c.SerializedProperties
                         };


                //if (request.Filters.Count > 0)
                //{
                //    request.Filters.ExcludeMember("SubjectsName");
                //    request.Filters.ExcludeMember("ProgrammeName");
                //    request.Filters.ExcludeMember("MaterialStatus");
                //    request.Filters.ExcludeMember("GroupName");
                //}

                //calc package size
                var assetTypes = Options.AssetTypes.ContentArchives ?? new Guid[] { };
                var contentIds1 = vm.Select(c => c.Id);


                //var query1 = _assetStore.Query().Where(a => contentIds1.Contains(a.ContentId.Value) && assetTypes.Contains(a.AssetTypeId.Value));


                //var assetIds1 = query1.Select(r => r.Id);
                //var lstAssetLocator1 = _assetLocatorStore
                //        .Query().Where(a => assetIds1.Contains(a.AssetId));

                //var totalPackageSizeStorage = query1.Where(al => lstAssetLocator1.Any(lal => lal.AssetId == al.Id)).Sum(a => a.PackageSize) ?? 0;

                var contentTypePackageSize = await _contentStore.GetContentArchiveLocationPackageSizeAsync(contentIds1.ToList(), assetTypes.ToList());

                var contentTypesData = _assetTypeStore.Query().Where(a => assetTypes.Contains(a.Id)).ToList();
                var tapes = _tapeRepository.Query().ToList();
                var locations = _storageLocationStore.Query().ToList();



                var dataSourceResult = await vm.ToDataSourceResultAsync(request);

                if (dataSourceResult.Data is IEnumerable<ContentArchiveVM> data)
                {
                    try
                    {

                        var contentIds = data.Select(c => c.Id);


                        //var query = _assetStore.Query().Where(a => contentIds.Contains(a.ContentId.Value) && assetTypes.Contains(a.AssetTypeId.Value));


                        //var assetIds = query.Select(r => r.Id);
                        //var lstAssetLocator = _assetLocatorStore
                        //        .Query().Where(a => assetIds.Contains(a.AssetId));



                        dataSourceResult.Data = data.Select(c =>
                        {
                            //var assets = query.Where(a => a.ContentId == c.Id);
                            //if (assets != null && assets.Count() > 0)
                            //{
                            //storage status
                            //var ids = assets.Select(a => a.Id);
                            //var assetLocators = lstAssetLocator.Where(a => ids.Contains(a.AssetId));
                            //var assetTypesPackageSize = assets.Where(al => assetLocators.Any(lal => lal.AssetId == al.Id)).ToList().GroupBy(a => a.AssetTypeId).ToDictionary(a => a.Key, a => a.ToList());
                            var contentTypePackageSizeData = _contentStore.GetContentArchiveLocationPackageSizeAsync(new List<Guid>() { c.Id }, assetTypes.ToList()).Result;
                            var stringType = "";
                            var stringLocation = "";
                            ////var locationsId = assetLocators.Select(al => al.StorageLocationId).Distinct().ToArray();
                            ////var locations = assetLocators.Select(b => b.StorageLocation).Distinct();
                            //if (assetLocators != null)
                            //{

                            var locationsPackageSize = contentTypePackageSizeData.GroupBy(a => a.ArchiveId).ToDictionary(a => a.Key, a => a.Sum(b => b.PackageSize));
                            if (locationsPackageSize.Count() > 0)
                            {
                                stringLocation = string.Join(",", locationsPackageSize.Select(a => { return locations.FirstOrDefault(b => b.Id == a.Key)?.Name + "(" + ToSize((double)a.Value) + ")"; }).ToList());
                            }

                            //}
                            var assetTypesPackageSize = contentTypePackageSizeData.GroupBy(a => a.AssetTypeId).ToDictionary(a => a.Key, a => a.Sum(b => b.PackageSize));
                            if (assetTypesPackageSize.Count() > 0)
                            {
                                stringType = string.Join(",", assetTypesPackageSize.Select(a => { return contentTypesData.FirstOrDefault(b => b.Id == a.Key)?.Name + "(" + ToSize((double)a.Value) + ")"; }).ToList());
                            }
                            if (!string.IsNullOrEmpty(stringType) || !string.IsNullOrEmpty(stringLocation))
                            {
                                c.StorageStatus = _localizer["Storages"].Value + ": " + stringLocation + " / " + _localizer["Asset Types"] + ": " + stringType;
                            }

                            //c.LocationPackageSize = assetTypesPackageSize.SelectMany(a => a.Value).Sum(a => a.PackageSize) ?? 0;


                            c.LocationPackageSize = contentTypePackageSizeData.Sum(a => a.PackageSize);
                            //Archive status

                            //var assetIds = assets.Select(a => a.Id).ToList();
                            try
                            {
                                var contentTypeTapePackageSizeData = _contentStore.GetContentArchiveTapePackageSizeAsync(new List<Guid>() { c.Id }, assetTypes.ToList()).Result;
                                //var assetTapes = _assetTapeStatisticRepository.Query().Include(a => a.Tape)
                                //.Where(a => assetIds.Contains(a.AssetId));

                                //if (assetTapes != null && assetTapes.Count() > 0)
                                //{
                                //    var assetIdsInTape = assetTapes.Select(a => a.AssetId);
                                //var assetTypesTapePackageSize = assets.Where(a => assetIdsInTape.Count() > 0 && assetIdsInTape.Contains(a.Id)).GroupBy(a => a.AssetTypeId).ToDictionary(a => a.Key, a => a.ToList());

                                var stringTypeTape = "";
                                var stringTape = "";
                                //var tapeIds = assetTapes.Select(a => a.TapeId).Distinct().ToList();

                                //var tapes = assetTapes.Select(a => a.Tape).ToList();
                                //if (tapes != null)
                                //{
                                //    var tapesPackageSize = tapeIds.ToDictionary(a => a, a => assets.Where(b => (assetTapes.Where(at => at.TapeId == a).Select(at => at.AssetId).ToList()).Contains(b.Id)).Select(ps => ps.PackageSize).Sum());

                                //    stringTape = string.Join(",", tapesPackageSize.Select(a => { return tapes.FirstOrDefault(l => l.Id == a.Key)?.TapeName + "(" + ToSize((double)a.Value) + ")"; }).ToList());


                                //}
                                //if (assetTypesTapePackageSize != null)
                                //{
                                //    stringTypeTape = string.Join(",", assetTypesTapePackageSize.Select(a => { return a.Value.FirstOrDefault()?.AssetType.Name + "(" + ToSize((double)a.Value.Sum(b => b.PackageSize)) + ")"; }).ToList());
                                //}
                                //if (!string.IsNullOrEmpty(stringTape) || !string.IsNullOrEmpty(stringTypeTape))
                                //{
                                //    c.ArchiveStatus = _localizer["Tapes"].Value + ": " + stringTape + " / " + _localizer["Asset Types"] + ": " + stringTypeTape;
                                //}

                                var tapesPackageSize = contentTypeTapePackageSizeData.GroupBy(a => a.ArchiveId).ToDictionary(a => a.Key, a => a.Sum(b => b.PackageSize));
                                if (tapesPackageSize.Count() > 0)
                                {
                                    stringTape = string.Join(",", tapesPackageSize.Select(a => { return tapes.FirstOrDefault(b => b.Id == a.Key)?.TapeName + "(" + ToSize((double)a.Value) + ")"; }).ToList());
                                }

                                //}
                                var assetTypesTapePackageSize = contentTypeTapePackageSizeData.GroupBy(a => a.AssetTypeId).ToDictionary(a => a.Key, a => a.Sum(b => b.PackageSize));
                                if (assetTypesTapePackageSize.Count() > 0)
                                {
                                    stringTypeTape = string.Join(",", assetTypesTapePackageSize.Select(a => { return contentTypesData.FirstOrDefault(b => b.Id == a.Key)?.Name + "(" + ToSize((double)a.Value) + ")"; }).ToList());
                                }
                                if (!string.IsNullOrEmpty(stringTape) || !string.IsNullOrEmpty(stringTypeTape))
                                {
                                    c.ArchiveStatus = _localizer["Tapes"].Value + ": " + stringTape + " / " + _localizer["Asset Types"] + ": " + stringTypeTape;
                                }

                                //c.TapePackageSize = assetTypesTapePackageSize.SelectMany(a => a.Value).Sum(a => a.PackageSize) ?? 0;

                                c.TapePackageSize = contentTypeTapePackageSizeData.Sum(a => a.PackageSize);
                                //}
                            }
                            catch (Exception ex)
                            {

                            }
                            //}
                            //c.PackageSize = assets != null ? assets.Sum(a => a.PackageSize ?? 0) : 0;

                            return c;
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Get queried content's active assets failed {ex.Message}");
                        _logger.LogTrace(ex, "Get queried content's active assets failed");
                    }
                }
                return Json(dataSourceResult);
            }
            catch (Exception ex)
            {
                return Json(new DataSourceResult() { Data = null, Total = 0, Errors = ex.Message });
            }
        }


        [HttpPost]
        [Permission("Index")]
        public async Task<IActionResult> GetAllProgrammeForGridAsync([DataSourceRequest] DataSourceRequest request,
            ProgrammeArchiveFilterModel model
            )
        {
            try
            {
                if (!model.EndDate.HasValue || !model.StartDate.HasValue)
                {
                    return Json(new DataSourceResult() { Data = null, Total = 0, Errors = _localizer["Start date and end date is required"] });
                }

                var programmes = (await _programmeManager.QueryAsync()).Where(a => !a.Disabled)
                    .Where(a => model.ProgrammeIds == null || model.ProgrammeIds.Count() == 0 || model.ProgrammeIds.Contains(a.Id))
                    ;

                DateTimeOffset? start = default;
                DateTimeOffset? end = default;

                if (model.StartDate.HasValue)
                {
                    start = model.StartDate.Value.Date;
                    end = start.Value.AddDays(1);
                }

                if (model.EndDate.HasValue)
                {
                    end = model.EndDate.Value.Date.AddDays(1);
                }


                //if (model.ProgrammeGroupId.HasValue)
                //{
                //    var programmes = _programmeManager.GetAuthorizedProgrammesAsync(ContentOperations.List, model.ProgrammeGroupId).Result
                //    .Where(p => !p.Disabled)
                //    .Where(p => !model.ChannelId.HasValue || p.ProgrammeChannels.Any(pc => pc.ChannelId == model.ChannelId.Value));
                //    var programmeIds = programmes.Select(a => a.Id);
                //    contents = contents.Where(m => programmeIds.Contains(m.ProgrammeId));
                //}

                var vm = from c in programmes
                             //join ce in episodes on c.Id equals ce.Id into temp
                             //from e in temp.DefaultIfEmpty()
                             //join cp in await _programmeManager.QueryAsync() on c.ProgrammeId equals cp.Id into cpjoin
                             //from p in cpjoin.DefaultIfEmpty()
                         select new ProgrammeArchiveVM
                         {
                             Id = c.Id,
                             Name = c.Name,
                         };
                var assetTypes = Options.AssetTypes.ContentArchives ?? new Guid[] { };

                var contentTypesData = _assetTypeStore.Query().Where(a => assetTypes.Contains(a.Id)).ToList();
                var tapes = _tapeRepository.Query().ToList();
                var locations = _storageLocationStore.Query().ToList();

                var dataSourceResult = await vm.ToDataSourceResultAsync(request);



                if (dataSourceResult.Data is IEnumerable<ProgrammeArchiveVM> data)
                {
                    try
                    {
                        //var programmeIds = data.Select(a => a.Id);
                        //var contents = (await _contentManager.QueryAsync()).Where(a => a.Status != MediaStatus.Removed)
                        //.Where(a => programmeIds.Contains(a.ProgrammeId))
                        //;

                        //if (start.HasValue)
                        //{
                        //    contents = contents.Where(c => c.BroadcastDate >= start);
                        //}
                        //if (end.HasValue)
                        //{
                        //    contents = contents.Where(c => c.BroadcastDate <= end);
                        //}

                      

                        //var lstId = contents.Select(a => a.Id).ToArray();
                        //var query = _assetStore.Query().Where(a => lstId.Contains(a.ContentId.Value) && assetTypes.Contains(a.AssetTypeId.Value));


                        //var assetIds = query.Select(r => r.Id);
                        //var lstAssetLocator = _assetLocatorStore
                        //        .Query().Where(a => assetIds.Contains(a.AssetId));


                        dataSourceResult.Data = data.Select(c =>
                        {
                            //var contentIds = contents.Where(a => a.ProgrammeId == c.Id).Select(c => c.Id).ToArray();
                            //var assets = query.Where(a => contentIds.Contains(a.ContentId.Value));
                            //if (assets != null)
                            //{
                            //storage status
                            //var ids = assets.Select(a => a.Id);
                            //var assetLocators = lstAssetLocator.Where(a => ids.Contains(a.AssetId));
                            //var assetTypesPackageSize = assets.Where(al => assetLocators.Any(lal => lal.AssetId == al.Id)).ToList().GroupBy(a => a.AssetTypeId).ToDictionary(a => a.Key, a => a.ToList());

                            var contentTypePackageSizeData = _contentStore.GetProgrammeArchiveLocationPackageSizeAsync(new List<Guid>() { c.Id }, assetTypes.ToList(),start.Value,end.Value).Result;
                            var stringType = "";
                            var stringLocation = "";
                            ////var locationsId = assetLocators.Select(al => al.StorageLocationId).Distinct().ToArray();
                            ////var locations = assetLocators.Select(b => b.StorageLocation).Distinct();
                            //if (assetLocators != null)
                            //{

                            var locationsPackageSize = contentTypePackageSizeData.GroupBy(a => a.ArchiveId).ToDictionary(a => a.Key, a => a.Sum(b => b.PackageSize));
                            if (locationsPackageSize.Count() > 0)
                            {
                                stringLocation = string.Join(",", locationsPackageSize.Select(a => { return locations.FirstOrDefault(b => b.Id == a.Key)?.Name + "(" + ToSize((double)a.Value) + ")"; }).ToList());
                            }

                            //}
                            var assetTypesPackageSize = contentTypePackageSizeData.GroupBy(a => a.AssetTypeId).ToDictionary(a => a.Key, a => a.Sum(b => b.PackageSize));
                            if (assetTypesPackageSize.Count() > 0)
                            {
                                stringType = string.Join(",", assetTypesPackageSize.Select(a => { return contentTypesData.FirstOrDefault(b => b.Id == a.Key)?.Name + "(" + ToSize((double)a.Value) + ")"; }).ToList());
                            }
                            if (!string.IsNullOrEmpty(stringType) || !string.IsNullOrEmpty(stringLocation))
                            {
                                c.StorageStatus = _localizer["Storages"].Value + ": " + stringLocation + " / " + _localizer["Asset Types"] + ": " + stringType;
                            }

                            //c.LocationPackageSize = assetTypesPackageSize.SelectMany(a => a.Value).Sum(a => a.PackageSize) ?? 0;


                            c.LocationPackageSize = contentTypePackageSizeData.Sum(a => a.PackageSize);
                            //Archive status

                            //var assetIds = assets.Select(a => a.Id).ToList();
                            try
                            {
                                var contentTypeTapePackageSizeData = _contentStore.GetProgrammeArchiveTapePackageSizeAsync(new List<Guid>() { c.Id }, assetTypes.ToList(), start.Value, end.Value).Result;
                                //var assetTapes = _assetTapeStatisticRepository.Query().Include(a => a.Tape)
                                //.Where(a => assetIds.Contains(a.AssetId));

                                //if (assetTapes != null && assetTapes.Count() > 0)
                                //{
                                //    var assetIdsInTape = assetTapes.Select(a => a.AssetId);
                                //var assetTypesTapePackageSize = assets.Where(a => assetIdsInTape.Count() > 0 && assetIdsInTape.Contains(a.Id)).GroupBy(a => a.AssetTypeId).ToDictionary(a => a.Key, a => a.ToList());

                                var stringTypeTape = "";
                                var stringTape = "";
                                //var tapeIds = assetTapes.Select(a => a.TapeId).Distinct().ToList();

                                //var tapes = assetTapes.Select(a => a.Tape).ToList();
                                //if (tapes != null)
                                //{
                                //    var tapesPackageSize = tapeIds.ToDictionary(a => a, a => assets.Where(b => (assetTapes.Where(at => at.TapeId == a).Select(at => at.AssetId).ToList()).Contains(b.Id)).Select(ps => ps.PackageSize).Sum());

                                //    stringTape = string.Join(",", tapesPackageSize.Select(a => { return tapes.FirstOrDefault(l => l.Id == a.Key)?.TapeName + "(" + ToSize((double)a.Value) + ")"; }).ToList());


                                //}
                                //if (assetTypesTapePackageSize != null)
                                //{
                                //    stringTypeTape = string.Join(",", assetTypesTapePackageSize.Select(a => { return a.Value.FirstOrDefault()?.AssetType.Name + "(" + ToSize((double)a.Value.Sum(b => b.PackageSize)) + ")"; }).ToList());
                                //}
                                //if (!string.IsNullOrEmpty(stringTape) || !string.IsNullOrEmpty(stringTypeTape))
                                //{
                                //    c.ArchiveStatus = _localizer["Tapes"].Value + ": " + stringTape + " / " + _localizer["Asset Types"] + ": " + stringTypeTape;
                                //}

                                var tapesPackageSize = contentTypeTapePackageSizeData.GroupBy(a => a.ArchiveId).ToDictionary(a => a.Key, a => a.Sum(b => b.PackageSize));
                                if (tapesPackageSize.Count() > 0)
                                {
                                    stringTape = string.Join(",", tapesPackageSize.Select(a => { return tapes.FirstOrDefault(b => b.Id == a.Key)?.TapeName + "(" + ToSize((double)a.Value) + ")"; }).ToList());
                                }

                                //}
                                var assetTypesTapePackageSize = contentTypeTapePackageSizeData.GroupBy(a => a.AssetTypeId).ToDictionary(a => a.Key, a => a.Sum(b => b.PackageSize));
                                if (assetTypesTapePackageSize.Count() > 0)
                                {
                                    stringTypeTape = string.Join(",", assetTypesTapePackageSize.Select(a => { return contentTypesData.FirstOrDefault(b => b.Id == a.Key)?.Name + "(" + ToSize((double)a.Value) + ")"; }).ToList());
                                }
                                if (!string.IsNullOrEmpty(stringTape) || !string.IsNullOrEmpty(stringTypeTape))
                                {
                                    c.ArchiveStatus = _localizer["Tapes"].Value + ": " + stringTape + " / " + _localizer["Asset Types"] + ": " + stringTypeTape;
                                }

                                //c.TapePackageSize = assetTypesTapePackageSize.SelectMany(a => a.Value).Sum(a => a.PackageSize) ?? 0;

                                c.TapePackageSize = contentTypeTapePackageSizeData.Sum(a => a.PackageSize);

                            }
                            catch (Exception ex)
                            {

                            }
                            //}



                            return c;
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Get queried content's active assets failed {ex.Message}");
                        _logger.LogTrace(ex, "Get queried content's active assets failed");
                    }
                }
                return Json(dataSourceResult);
            }
            catch (Exception ex)
            {
                return Json(new DataSourceResult() { Data = null, Total = 0, Errors = ex.Message });
            }
        }

        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IEnumerable<SelectListItem>> GetProgrammeDropdownListAsync()
        {
            var employees = (await _programmeManager.QueryAsync())
                .Where(a => !a.Disabled)
            .Select(m => new SelectListItem() { Value = m.Id.ToString(), Text = m.Name }).OrderBy(item => item.Text)
            .ToList();
            return employees;

        }

        private string[] suffixes = new[] { " B", " KB", " MB", " GB", " TB", " PB" };

        public string ToSize(double number, int precision = 1)
        {
            // unit's number of bytes
            const double unit = 1024;
            // suffix counter
            int i = 0;
            // as long as we're bigger than a unit, keep going
            while (number > unit)
            {
                number /= unit;
                i++;
            }
            // apply precision and current suffix
            return Math.Round(number, precision) + suffixes[i];
        }

        [HttpGet]
        public async Task<IActionResult> QueueContentsJobAsync(Guid[] programmeIds, DateTime? startDate, DateTime? endDate, string? searchText, ContentArchiveFilterProfile filterProfile, Guid templateId)
        {
            try
            {
                if (!startDate.HasValue || !endDate.HasValue)
                {
                    throw new Exception("Select start date and end date");
                }
                if (templateId == Guid.Empty)
                {
                    throw new Exception("Template is required");
                }
                if (_jobManager == null || _templateManager == null)
                {
                    throw new Exception("Not supported yet");
                }

                var (templateState, template) = await _templateManager.ReadByIdAsync(templateId);
                templateState.ThrowIfNotSuccess();

                if (template == null)
                {
                    throw new Exception("Template not found");
                }

                return View(new ContentArchiveJobsViewModel
                {
                    Name = template.Name,
                    TemplateId = template.Id,
                    SearchText = searchText,
                    StartDate = startDate,
                    EndDate = endDate,
                    ProgrammeIds = programmeIds,
                    FilterProfile = filterProfile
                });
            }
            catch (Exception ex)
            {
                return View(new ContentArchiveJobsViewModel
                {
                    Message = ex.Message
                });
            }
        }

        private async Task<(OperationResult State, ContentArchiveJobsViewModel Model)> CreateContentJobsModelAsync(Guid[] programmeIds, DateTime? startDate, DateTime? endDate, string? searchText, ContentArchiveFilterProfile filterProfile, Guid templateId)
        {
            try
            {
                IEnumerable<Guid> allowed = new List<Guid>();

                if (!startDate.HasValue || !endDate.HasValue)
                {
                    throw new Exception("Select start date and end date");
                }

                if (templateId == Guid.Empty)
                {
                    throw new Exception("Template is required");
                }
                if (_jobManager == null || _templateManager == null)
                {
                    throw new Exception("Not supported yet");
                }

                var (templateState, template) = await _templateManager.ReadByIdAsync(templateId);
                templateState.ThrowIfNotSuccess();

                if (template == null)
                {
                    throw new Exception("Template not found");
                }
                var contents = (await _contentManager.QueryAsync(searchText)).Where(a => a.Status != MediaStatus.Removed)
                    .Where(a => programmeIds == null || programmeIds.Count() == 0 || programmeIds.Contains(a.ProgrammeId))
                    ;

                DateTimeOffset? start = default;
                DateTimeOffset? end = default;

                if (startDate.HasValue)
                {
                    start = startDate.Value.Date;
                    end = start.Value.AddDays(1);
                }

                if (endDate.HasValue)
                {
                    end = endDate.Value.Date.AddDays(1);
                }
                if (start.HasValue)
                {
                    contents = contents.Where(c => c.BroadcastDate >= start);
                }
                if (end.HasValue)
                {
                    contents = contents.Where(c => c.BroadcastDate <= end);
                }
                //var episodes = (await _contentEpisodeManager.GetInfoContentEpisode());
                if (filterProfile == ContentArchiveFilterProfile.HasFiles)
                {
                    var assetTypes = new List<Guid>();


                    assetTypes.AddRange(Options.AssetTypes.Production ?? new Guid[] { });
                    assetTypes.AddRange(Options.AssetTypes.Broadcast ?? new Guid[] { });
                    assetTypes.AddRange(Options.AssetTypes.Temporary ?? new Guid[] { });
                    assetTypes.AddRange(Options.AssetTypes.Distribution ?? new Guid[] { });
                    assetTypes.Add(Options.AssetTypes.Docs);


                    contents = _contentStore.FilterByAssetType(contents, assetTypes.Where(t => t != Guid.Empty).Distinct().ToArray(), null);
                }

                return (OperationResult.Success, new ContentArchiveJobsViewModel
                {
                    Contents = contents.ToList(),
                    Name = template.Name,
                    TemplateId = template.Id,
                    SearchText = searchText,
                    StartDate = startDate,
                    EndDate = endDate,
                    ProgrammeIds = programmeIds,
                    FilterProfile = filterProfile
                });
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }

        [HttpPost]
        public async Task<IActionResult> QueueContentsJobAsync(ContentArchiveJobsViewModel model)
        {
            try
            {
                var (templateState, jobsModel) = await CreateContentJobsModelAsync(model.ProgrammeIds, model.StartDate, model.EndDate, model.SearchText, model.FilterProfile, model.TemplateId);
                var message = "";
                if (templateState.Succeeded && jobsModel != null)
                {
                    var contentsForJob = jobsModel.Contents;
                    var parameters = !string.IsNullOrEmpty(model.Parameters) ? JsonConvert.DeserializeObject<IDictionary<string, string>>(model.Parameters)
                                : new Dictionary<string, string>();
                    Guid? parentId = null;
                    if (contentsForJob.Count() > 1)
                    {
                        var (state, job) = await _jobManager.AddAsync(new Job
                        {
                            JobTemplateId = jobsModel.TemplateId,
                            Name = jobsModel.Name,
                            Description = string.IsNullOrEmpty(model.Description)
                                ? $"{jobsModel.Name} multiple contents {TimeHelper.ToStringBySystemTimeZoneId(DateTimeOffset.Now, User.GetTimeZone())}"
                                : model.Description,
                            Priority = model.Priority,
                            CreatedUser = User.GetName(),
                            JobState = JobState.Empty,
                            JobStatus = JobStatus.WaitingForChild,
                            Parameters = JsonConvert.SerializeObject(parameters)
                        });
                        parentId = job?.Id;
                    }

                    var (state1, rs) = await _jobManager.AddRangeAsync(contentsForJob.Select(a =>
                    {
                        parameters["$ExternalId"] = a.Id.ToString();

                        //parameters = new Dictionary<string, string> {
                        //        { "$ExternalId", a.Id.ToString()}
                        //    };
                        return new Job
                        {
                            JobTemplateId = jobsModel.TemplateId,
                            Name = jobsModel.Name,
                            Description = a.Code + " - " + a.Name,
                            Priority = model.Priority,
                            CreatedUser = User.GetName(),
                            JobState = JobState.Empty,
                            JobStatus = JobStatus.New,
                            Parameters = JsonConvert.SerializeObject(parameters),
                            ParentId = parentId
                        };
                    }));
                    message = state1.Succeeded ? "Succeeded" : state1.ToString();
                }
                else if (!templateState.Succeeded)
                {
                    message = templateState.ToString();
                }
                else
                {
                    message = "JobTemplate not found";
                }

                return Json(new OperationResult { Message = _localizer[message] }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(null, ex.Message));
            }
        }


        [HttpGet]
        public async Task<IActionResult> QueueProgrammesJobAsync(Guid[] ids, Guid templateId, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                if (!ids.Any())
                {
                    throw new Exception("Select contents first");
                }
                if (!startDate.HasValue || !endDate.HasValue)
                {
                    throw new Exception("Select start date and end date");
                }
                if (templateId == Guid.Empty)
                {
                    throw new Exception("Template is required");
                }
                if (_jobManager == null || _templateManager == null)
                {
                    throw new Exception("Not supported yet");
                }

                var (templateState, template) = await _templateManager.ReadByIdAsync(templateId);
                templateState.ThrowIfNotSuccess();

                if (template == null)
                {
                    throw new Exception("Template not found");
                }

                var query = await _programmeManager.QueryAsync();
                var programmes = query.Where(c => ids.Contains(c.Id)).ToList();
                var model = new ProgrammeArchiveJobsViewModel
                {
                    Programmes = programmes,
                    Name = template.Name,
                    TemplateId = template.Id,
                    StartDate = startDate,
                    EndDate = endDate,
                };
                return View(model);
            }
            catch (Exception ex)
            {
                return View(new ProgrammeArchiveJobsViewModel
                {
                    Message = ex.Message
                });
            }
        }

        private async Task<(OperationResult State, ProgrammeArchiveJobsViewModel Model)> CreateProgrammeJobsModelAsync(Guid[] ids, Guid templateId, DateTime? startDate, DateTime? endDate)
        {
            try
            {
                IEnumerable<Guid> allowed = new List<Guid>();

                if (!ids.Any())
                {
                    throw new Exception("Select programme first");
                }

                if (templateId == Guid.Empty)
                {
                    throw new Exception("Template is required");
                }
                if (_jobManager == null || _templateManager == null)
                {
                    throw new Exception("Not supported yet");
                }

                var (templateState, template) = await _templateManager.ReadByIdAsync(templateId);
                templateState.ThrowIfNotSuccess();

                if (template == null)
                {
                    throw new Exception("Template not found");
                }

                var query = await _programmeManager.QueryAsync();
                var programmes = query.Where(c => ids.Contains(c.Id)).ToList();
                var contents = (await _contentManager.QueryAsync()).Where(a => a.Status != MediaStatus.Removed)
                    .Where(a => ids.Contains(a.ProgrammeId))
                    ;

                DateTimeOffset? start = default;
                DateTimeOffset? end = default;

                if (startDate.HasValue)
                {
                    start = startDate.Value.Date;
                    end = start.Value.AddDays(1);
                }

                if (endDate.HasValue)
                {
                    end = endDate.Value.Date.AddDays(1);
                }
                if (start.HasValue)
                {
                    contents = contents.Where(c => c.BroadcastDate >= start);
                }
                if (end.HasValue)
                {
                    contents = contents.Where(c => c.BroadcastDate <= end);
                }
                return (OperationResult.Success, new ProgrammeArchiveJobsViewModel
                {
                    Contents = contents.ToList(),
                    Programmes = programmes,
                    Name = template.Name,
                    TemplateId = template.Id,
                    StartDate = startDate,
                    EndDate = endDate
                });
            }
            catch (Exception ex)
            {
                return (OperationResult.Failed(ex), null);
            }
        }

        [HttpPost]
        public async Task<IActionResult> QueueProgrammesJobAsync(ProgrammeArchiveJobsViewModel model)
        {
            try
            {
                var (templateState, jobsModel) = await CreateProgrammeJobsModelAsync(model.Ids, model.TemplateId, model.StartDate, model.EndDate);
                var message = "";
                if (templateState.Succeeded && jobsModel != null)
                {
                    var contentsForJob = jobsModel.Contents;
                    var parameters = !string.IsNullOrEmpty(model.Parameters) ? JsonConvert.DeserializeObject<IDictionary<string, string>>(model.Parameters)
                                : new Dictionary<string, string>();
                    Guid? parentId = null;
                    if (contentsForJob.Count() > 1)
                    {
                        var (state, job) = await _jobManager.AddAsync(new Job
                        {
                            JobTemplateId = jobsModel.TemplateId,
                            Name = jobsModel.Name,
                            Description = string.IsNullOrEmpty(model.Description)
                                ? $"{jobsModel.Name} multiple contents {TimeHelper.ToStringBySystemTimeZoneId(DateTimeOffset.Now, User.GetTimeZone())}"
                                : model.Description,
                            Priority = model.Priority,
                            CreatedUser = User.GetName(),
                            JobState = JobState.Empty,
                            JobStatus = JobStatus.WaitingForChild,
                            Parameters = JsonConvert.SerializeObject(parameters)
                        });
                        parentId = job?.Id;
                    }

                    var (state1, rs) = await _jobManager.AddRangeAsync(contentsForJob.Select(a =>
                    {
                        parameters["$ExternalId"] = a.Id.ToString();


                        return new Job
                        {
                            JobTemplateId = jobsModel.TemplateId,
                            Name = jobsModel.Name,
                            Description = a.Code + " - " + a.Name,
                            Priority = model.Priority,
                            CreatedUser = User.GetName(),
                            JobState = JobState.Empty,
                            JobStatus = JobStatus.New,
                            Parameters = JsonConvert.SerializeObject(parameters),
                            ParentId = parentId
                        };
                    }));
                    message = state1.Succeeded ? "Succeeded" : state1.ToString();
                }
                else if (!templateState.Succeeded)
                {
                    message = templateState.ToString();
                }
                else
                {
                    message = "JobTemplate not found";
                }

                return Json(new OperationResult { Message = _localizer[message] }.OperationSucceeded());
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(null, ex.Message));
            }
        }

    }
}
