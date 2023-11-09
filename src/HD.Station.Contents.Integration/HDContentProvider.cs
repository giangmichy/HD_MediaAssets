using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using HD.Data;
using HD.Station.Contents.Data;
using HD.Station.Contents.Stores;
using Newtonsoft.Json.Linq;
using Microsoft.EntityFrameworkCore;
using HD.Station.MediaAssets;
using Microsoft.Extensions.Options;
using HD.Station.MediaAssets.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using HD.Station.Contents.Integration.Model;
using System.Collections;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using HD.Station.Contents.Integration.Utilities;
using Microsoft.VisualBasic;
using HD.Station.Contents.Censorship;

namespace HD.Station.Contents.Integration
{
    public class HDContentProvider : ContentProviderBase
    {
        private readonly IOptionsSnapshot<ContentOptions> _contentOptions;
        private IContentStore _contentStore;
        private IContentSubjectStore _contentSubjectStore;
        private IMediaAssetService _mediaAssetService;
        private IContentActiveAssetStore _activeAssetStore;
        private IAssetStore _assetStore;
        private INotificationService _notificationService;
        private IApprovalStateStore _approvalStateStore;
        public HDContentProvider(IContentStore contentStore,
            IContentSubjectStore contentSubjectStore,
            IMediaAssetService mediaAssetService,
            IContentActiveAssetStore contentActiveAssetStore,
            IAssetStore assetStore,
            IContentsManager contentsManager,
            IOptionsSnapshot<ContentOptions> contentOptions,
            INotificationService notificationService
            )
        {
            _contentStore = contentStore;
            _contentSubjectStore = contentSubjectStore;
            _mediaAssetService = mediaAssetService;
            _activeAssetStore = contentActiveAssetStore;
            _assetStore = assetStore;
            _contentOptions = contentOptions;
            _notificationService = notificationService;
        }

        public override Guid Id { get; protected set; }



        public override JObject Settings { get; protected set; } = new JObject();


        public override bool IsUpdateSupported { get; }

        public override string DisplayName { get; protected set; }
        private static Expression<Func<T, bool>>? ReplaceParameter<T>(LambdaExpression expr)
        {
            try
            {
                if (expr.Parameters.Count != 1)
                    throw new ArgumentException("Expected 1 parameter", nameof(expr));

                var newParameter = Expression.Parameter(typeof(T), expr.Parameters[0].Name);
                var visitor = new ParameterReplaceVisitor()
                {
                    Target = expr.Parameters[0],
                    Replacement = newParameter,
                };
                var rewrittenBody = visitor.Visit(expr.Body);
                return Expression.Lambda<Func<T, bool>>(rewrittenBody, newParameter);
            }
            catch (Exception ex)
            {
                //throw new ArgumentException(ex.Message);
                return null;
            }

        }
        public override async Task<IEnumerable<IContent>> FindAllAsync(Expression<Func<IContent, bool>> predicate, CancellationToken token)
        {
            if (predicate == null)
            {
                throw new Exception("Predicate is null");
            }
            var result = new List<IContent>();
            var contents = new List<Content>();
            var lambda = ReplaceParameter<Content>(predicate);
            if (lambda == null)
            {
                return result;
            }
            else
            {
                contents = await _contentStore.Query().Include(x => x.Programme).Include(x => x.Group).Where(lambda).Take(100).ToListAsync();
            }

            if (contents.Any())
            {
                foreach (var content in contents)
                {
                    var contentModel = new HDContent
                    {
                        Id = content.Id,
                        Code = content.Code,
                        Name = content.Name,
                        Description = content?.Description ?? "",
                        CreatedDate = content.CreatedDate,
                        CreatedUser = content.CreatedUser,
                        ParentId = content.ParentId,
                        ProgrammeId = content.ProgrammeId,
                        Duration = content.Duration,
                        BroadcastDate = content.BroadcastDate,
                        RunCount = content.RunCount,
                        ProgrammeName = content.Programme?.Name ?? "",
                        GroupName = content.Group?.Name,
                        OUId = content.OUId,
                    };
                    result.Add(contentModel);
                }
            }
            return result;
        }
        public override async Task<IContent?> FindAsync(Expression<Func<IContent, bool>> predicate, CancellationToken token)
        {
            if (predicate == null)
            {
                return null;
            }
            var lambda = ReplaceParameter<Content>(predicate);
            if (lambda == null)
            {
                return null;
            }
            var content = await _contentStore.Query().Include(x => x.Group).Where(lambda).FirstOrDefaultAsync();
            if (content != null)
            {
                var contentModel = new HDContent
                {
                    Id = content.Id,
                    Code = content.Code,
                    Name = content.Name,
                    Description = content?.Description ?? "",
                    CreatedDate = content.CreatedDate,
                    CreatedUser = content.CreatedUser,
                    ParentId = content.ParentId,
                    ProgrammeId = content.ProgrammeId,
                    Duration = content.Duration,
                    BroadcastDate = content.BroadcastDate,
                    RunCount = content.RunCount,
                    ProgrammeName = content.Programme?.Name,
                    GroupName = content.Group?.Name,
                    OUId = content.OUId,
                };
                return contentModel;
            }
            return null;
        }
        public override async Task<IContent?> FindCodeAsync(string code, CancellationToken token)
        {
            try
            {
                var content = await _contentStore.Query().Include(x => x.Group).Where(c => c.Code == code).FirstOrDefaultAsync();
                if (content != null)
                {
                    var contentModel = new HDContent
                    {
                        Id = content.Id,
                        Code = content.Code,
                        Name = content.Name,
                        Description = content?.Description ?? "",
                        CreatedDate = content.CreatedDate,
                        CreatedUser = content.CreatedUser,
                        ParentId = content.ParentId,
                        ProgrammeId = content.ProgrammeId,
                        Duration = content.Duration,
                        BroadcastDate = content.BroadcastDate,
                        RunCount = content.RunCount,
                        ProgrammeName = content.Programme?.Name,
                        GroupName = content.Group?.Name,
                        OUId = content.OUId,
                    };
                    return contentModel;
                }
                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.ToString());
            }
        }
        public override async Task<IEnumerable<IContent>> GetAsync(CancellationToken token, params Guid[] ids)
        {
            var result = new List<IContent>();
            if (ids != null)
            {
                var contents = await _contentStore.Query().Include(x => x.Group)
                    .Where(x => x.Status != MediaStatus.Removed)
                    .Where(c => ids.Contains(c.Id)).ToListAsync();
                if (contents != null && contents.Any())
                {
                    foreach (var content in contents)
                    {
                        var contentModel = new HDContent
                        {
                            Id = content.Id,
                            Code = content.Code,
                            Name = content.Name,
                            Description = content?.Description ?? "",
                            CreatedDate = content.CreatedDate,
                            CreatedUser = content.CreatedUser,
                            ParentId = content.ParentId,
                            ProgrammeId = content.ProgrammeId,
                            Duration = content.Duration,
                            BroadcastDate = content.BroadcastDate,
                            RunCount = content.RunCount,
                            ProgrammeName = content.Programme?.Name,
                            GroupName = content.Group?.Name,
                            OUId = content.OUId,
                        };
                        result.Add(contentModel);
                    }
                }
            }
            return result;
        }
        public override async Task<Dictionary<Guid, ContentColor[]>> GetContentsColors(Guid[] ids, CancellationToken token, params string[] issuers)
        {
            var contentColors = new Dictionary<Guid, ContentColor[]>();
            var contentSubjects = (await _contentSubjectStore.Query().Include(a => a.Subject).Where(a => ids.Contains(a.ContentId))
                            .Where(a => !string.IsNullOrEmpty(a.Subject.Color)).ToListAsync()).GroupBy(a => a.ContentId);

            //var contentColors = contentSubjects.GroupBy(x => x.ContentId).ToDictionary(x => x.Key, new List<ContentColor>().ToArray());
            if (contentSubjects != null)
            {
                foreach (var groupContent in contentSubjects)
                {

                    var colors = new List<ContentColor>();
                    foreach (var content in groupContent)
                    {
                        var contentColor = new ContentColor(content.Subject?.Name ?? "", "Subject", content.Subject?.Color ?? "");
                        colors.Add(contentColor);
                    }

                    var arr = colors.ToArray();
                    contentColors.Add(groupContent.Key, arr);
                }
            }
            return contentColors;
        }

        public override string GetContentSelectorUrl()
        {
            return $"/MAM/Content/ContentMultiSelector";
        }
        public override Task<Dictionary<Guid, NetworkUri[]>> GetContentsUrisAsync(Guid[] ids, Dictionary<string, object> data, CancellationToken token, params UriType[] types) => throw new NotImplementedException();
        public override Task<NetworkUri[]> GetContentUrisAsync(Guid id, Dictionary<string, object> data, CancellationToken token, params UriType[] types) => throw new NotImplementedException();
        public override Task<NetworkUri[]> GetMediaUrisAsync(Guid mediaId, Dictionary<string, object> data, CancellationToken token, params UriType[] types) => throw new NotImplementedException();
        public override async Task<IMedia[]> GetProductionsAsync(Guid id, string? target, CancellationToken token)
        {

            List<IMedia> productions = new List<IMedia>();
            if (target == "broadcast")
            {
                var assetTypes = _contentOptions.Value.AssetTypes.Broadcast ?? new Guid[] { };
                var assets = _assetStore.Query()
                   .Where(a => assetTypes.Contains((Guid)a.AssetTypeId))
                   .Where(a => a.ContentId == id).ToList();

                var activedAssets = (await _mediaAssetService.GetLstActivatedAssetAsync(id)).ToList();
                foreach (var asset in assets)
                {
                    var media = new HDMediaAssets()
                    {
                        Id = asset.Id,
                        Name = asset.Name,
                        AssetTypeId = asset.AssetTypeId,
                        TypeName = asset.AssetType.Name,
                        ApprovalStatus = asset.ApprovalState.GetValueOrDefault(),
                        Status = asset.Status,
                        Offset = 0,
                        Duration = asset.MediaAsset.Duration.Value == null ? asset.MediaAsset.Duration.Value : 0,
                        PackageSize = asset.PackageSize.Value,
                        IsActive = activedAssets.Any(a => a.Id == asset.Id)
                    };
                    productions.Add(media);
                }
            }
            if (target == "broadcast-active")
            {
                var assetTypes = _contentOptions.Value.AssetTypes.Broadcast ?? new Guid[] { };
                var assets = _assetStore.Query()
                   .Where(a => assetTypes.Contains((Guid)a.AssetTypeId))
                   .Where(a => a.ContentId == id).ToList();

                var activedAssets = (await _mediaAssetService.GetLstActivatedAssetAsync(id)).ToList();
                foreach (var asset in assets)
                {
                    var media = new HDMediaAssets()
                    {
                        Id = asset.Id,
                        Name = asset.Name,
                        AssetTypeId = asset.AssetTypeId,
                        TypeName = asset.AssetType.Name,
                        ApprovalStatus = asset.ApprovalState.GetValueOrDefault(),
                        Status = asset.Status,
                        Offset = 0,
                        Duration = asset.MediaAsset.Duration.Value,
                        PackageSize = asset.PackageSize.Value,
                        IsActive = activedAssets.Any(a => a.Id == asset.Id)
                    };
                    if (media.IsActive)
                    {
                        productions.Add(media);
                    }
                }
            }

            if (target == "active")
            {
                var activeAssets = (await _mediaAssetService.GetLstActivatedAssetAsync(id)).ToList();
                if (activeAssets.Count > 0)
                {
                    foreach (var asset in activeAssets)
                    {
                        var media = new HDMediaAssets()
                        {
                            Id = asset.Id,
                            Name = asset.Name,
                            AssetTypeId = asset.AssetTypeId,
                            TypeName = asset.AssetType.Name,
                            ApprovalStatus = asset.ApprovalState.GetValueOrDefault(),
                            Status = asset.Status
                        };
                        productions.Add(media);
                    }
                    return productions.ToArray();
                }
            }
            if (target == "production-active")
            {
                var activedAsset = _activeAssetStore.Query()
                   .Where(aa => _contentOptions.Value.AssetTypes.Production.Contains((Guid)aa.AssetTypeId))
                   .Where(a => a.ContentId == id).FirstOrDefault();
                if (activedAsset != null)
                {
                    var assets = _assetStore.Query()
                   .Include(a => a.MediaAsset)
                   .Where(a => a.Id == activedAsset.ActiveAssetId).ToList();
                    foreach (var asset in assets)
                    {
                        var media = new HDMediaAssets()
                        {
                            Id = asset.Id,
                            Name = asset.Name,
                            AssetTypeId = asset.AssetTypeId,
                            TypeName = asset.AssetType.Name,
                            ApprovalStatus = asset.ApprovalState.GetValueOrDefault(),
                            Status = asset.Status,
                            Offset = 0,
                            Duration = asset.MediaAsset.Duration.Value,
                            PackageSize = asset.PackageSize.Value
                        };
                        productions.Add(media);
                    }
                    return productions.ToArray();
                }
            }
            return productions.ToArray();
        }
        public override Task<IScript[]> GetScriptsAsync(Guid id, string? target, CancellationToken token) => throw new NotImplementedException();
        public override Task<NetworkUri[]> GetScriptUrisAsync(Guid scriptId, Dictionary<string, object> data, CancellationToken token, params UriType[] types) => throw new NotImplementedException();
        public override void Initialize(Guid id, string displayName, JObject settings)
        {
            this.Id = id;
            this.DisplayName = displayName;
            this.Settings = settings;
        }
        public override async Task<OperationResult> UpdateAsync(IContent model, CancellationToken token)
        {
            try
            {
                if (model != null)
                {
                    var content = await _contentStore.GetByIdAsync(model.Id);
                    if (content != null)
                    {
                        content.Description = model.Description;
                        content.Name = model.Name;
                        content.ParentId = model.ParentId;
                        var rs = await _contentStore.UpdateAsync(content);
                        return rs;
                    }
                    return OperationResult.Success;
                }
                return OperationResult.Failed(new KeyNotFoundException());
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
        public async Task<ApprovalStatus?> GetApprovalStatusAsync(Guid id)
        {
            try
            {
                var state = (await _approvalStateStore.FindAllAsync(x => x.ContentId == id)).OrderByDescending(x => x.ApprovalDate).FirstOrDefault();
                return state?.State;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
