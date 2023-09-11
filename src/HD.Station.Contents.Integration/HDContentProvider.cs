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

namespace HD.Station.Contents.Integration
{
    public class HDContentProvider : ManagerBase<Content, Guid>, IContentProvider
    {
        private readonly IOptionsSnapshot<ContentOptions> _contentOptions;
        private IContentSubjectStore _contentSubjectStore;
        private IMediaAssetService _mediaAssetService;
        private IContentActiveAssetStore _activeAssetStore;
        private IAssetStore _assetStore;
        private IContentsManager _contentsManager;
        public HDContentProvider(IServiceProvider serviceProvider, IStore<Content, Guid> store,
            IContentSubjectStore contentSubjectStore,
            IMediaAssetService mediaAssetService,
            IContentActiveAssetStore contentActiveAssetStore,
            IAssetStore assetStore,
            IContentsManager contentsManager,
            IOptionsSnapshot<ContentOptions> contentOptions
            ) : base(serviceProvider, store)
        {
            _contentSubjectStore = contentSubjectStore;
            _mediaAssetService = mediaAssetService;
            _activeAssetStore = contentActiveAssetStore;
            _assetStore = assetStore;
            _contentsManager = contentsManager;
            _contentOptions = contentOptions;
        }

        public Guid Id => throw new NotImplementedException();

        public string DisplayName => throw new NotImplementedException();

        public JObject Settings => throw new NotImplementedException();

        public bool IsUpdateSupported => throw new NotImplementedException();

        public Task<IEnumerable<IContent>> FindAllAsync(Expression<Func<Content, bool>> predicate, CancellationToken token) => throw new NotImplementedException();
        public Task<IEnumerable<IContent>> FindAllAsync(Expression<Func<IContent, bool>> predicate, CancellationToken token) => throw new NotImplementedException();
        public Task<IContent> FindAsync(Expression<Func<IContent, bool>> predicate, CancellationToken token) => throw new NotImplementedException();
        public Task<IContent> FindCodeAsync(string code, CancellationToken token) => throw new NotImplementedException();
        public async Task<IEnumerable<IContent>> GetAsync(CancellationToken token, params Guid[] ids)
        {
            var contents = (await _contentsManager.QueryAsync()).Where(c => ids.Contains(c.Id));
            return (IEnumerable<IContent>)contents;
        }
        public async Task<Dictionary<Guid, ContentColor[]>> GetContentsColors(Guid[] ids, CancellationToken token, params string[] issuers)
        {
            var contentColors = new Dictionary<Guid, ContentColor[]>();
            var contentSubjects = await _contentSubjectStore.Query().Include(a => a.Subject).Where(a => ids.Contains(a.ContentId))
                            .Where(a => !string.IsNullOrEmpty(a.Subject.Color)).DistinctBy(a => a.ContentId)
                            .ToListAsync();
            //var contentColors = contentSubjects.GroupBy(x => x.ContentId).ToDictionary(x => x.Key, new List<ContentColor>().ToArray());
            if (contentSubjects != null)
            {
                foreach (var subject in contentSubjects)
                {
                    var colors = new List<ContentColor>();
                    var contentColor = new ContentColor("Color", "Subject", subject.Subject.Color);

                    colors.Add(contentColor);
                    var arr = colors.ToArray();
                    contentColors.Add(subject.ContentId, arr);
                }
            }
            return contentColors;
        }
        public string GetContentSelectorUrl(Guid? parentId)
        {
            return "ContentMultiSelector";
        }
        public Task<Dictionary<Guid, NetworkUri[]>> GetContentsUrisAsync(Guid[] ids, CancellationToken token, params UriType[] types) => throw new NotImplementedException();
        public Task<NetworkUri[]> GetContentUrisAsync(Guid id, CancellationToken token, params UriType[] types) => throw new NotImplementedException();
        public Task<NetworkUri[]> GetMediaUrisAsync(Guid mediaId, CancellationToken token, params UriType[] types) => throw new NotImplementedException();
        public async Task<IMedia[]> GetProductionsAsync(Guid id, string? target, CancellationToken token)
        {

            IMedia[] productions = new MediaAssets[9];
            if (target == "active")
            {
                var activeAssets = (await _mediaAssetService.GetLstActivatedAssetAsync(id)).ToList();
                if (activeAssets.Count > 0)
                {
                    var firstAsset = activeAssets.FirstOrDefault();
                    IMedia asset = new MediaAssets()
                    {
                        Id = firstAsset.Id,
                        Name = firstAsset.Name,
                        TypeName = firstAsset.AssetType.Name,
                        IsApproved = firstAsset.ApprovalState.Value == MediaApprovalState.Approved ? true : false,
                    };
                    productions[0] = asset;
                    return productions;
                }
            }
            if (target == "duration")
            {
                var activedAsset = _activeAssetStore.Query()
                   .Where(aa => _contentOptions.Value.AssetTypes.Production.Contains((Guid)aa.AssetTypeId))
                   .Where(a => a.ContentId == id).FirstOrDefault();
                if (activedAsset != null)
                {
                    var production = _assetStore.Query()
                   .Include(a => a.MediaAsset)
                   .Where(a => a.Id == activedAsset.ActiveAssetId).FirstOrDefault();
                    IMedia media = new MediaAssets()
                    {
                        Id = production.Id,
                        Name = production.Name,
                        TypeName = production.AssetType.Name,
                        IsApproved = production.ApprovalState.Value == MediaApprovalState.Approved ? true : false,
                        Offset = 0,
                        Duration = production.MediaAsset.Duration.Value,
                        PackageSize = production.PackageSize.Value
                    };
                    productions[0] = media;
                    return productions;
                }
            }
            return productions;
        }
        public Task<IScript[]> GetScriptsAsync(Guid id, string? target, CancellationToken token) => throw new NotImplementedException();
        public Task<NetworkUri[]> GetScriptUrisAsync(Guid scriptId, CancellationToken token, params UriType[] types) => throw new NotImplementedException();
        public void Initialize(Guid id, string displayName, JObject settings) => throw new NotImplementedException();
        public Task<OperationResult> UpdateAsync(IContent content, CancellationToken token) => throw new NotImplementedException();
    }
}
