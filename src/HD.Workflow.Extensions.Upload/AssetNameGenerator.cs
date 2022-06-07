using HD.Station.MediaAssets;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Caching.Memory;

namespace HD.Station.WebComponents.Upload
{
    public class AssetNameGenerator : IAssetNameGenerator
    {
        private IUploadDirectoryGenerator _directoryGenerator;
        private IUploadNameGenerator _nameGenerator;
        private IMemoryCache _cache;
        public AssetNameGenerator(
            IUploadDirectoryGenerator directoryGenerator,
            IUploadNameGenerator nameGenerator,
            IMemoryCache memCache)
        {
            _directoryGenerator = directoryGenerator;
            _nameGenerator = nameGenerator;
            _cache = memCache;
        }

        public Task<string> GetAssetNameAsync(Guid contentId, Guid assetTypeId, string originName, int length = 200)
        {
            return _nameGenerator.GetAssetNameAsync(new UploadingAsset {
                ExternalId = contentId,
                AssetTypeId = assetTypeId,
                ClientFileName = originName
            }, null, length);
        }

        public async Task<string> GetDirectoryAsync(Guid contentId, Guid assetTypeId, string originName, int length = 200)
        {
			return await DirectoryFactoryAsync(contentId, assetTypeId, originName, length);

			return await _cache.GetOrCreateAsync((contentId, assetTypeId, originName), f =>
            {
                f.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
                return DirectoryFactoryAsync(contentId, assetTypeId, originName, length);
            });
        }

        Task<string> DirectoryFactoryAsync(Guid contentId, Guid assetTypeId, string originName, int length = 200)
        {
            return _directoryGenerator.GetDirectoryAsync(new UploadingAsset { ExternalId = contentId, AssetTypeId = assetTypeId, ClientFileName = originName }, length);
        }

        public Task<string> GetFileNameAsync(Guid contentId, Guid assetTypeId, string originName, int length = 200)
        {
            return _nameGenerator.GetFilenameAsync(new UploadingAsset { ExternalId = contentId, AssetTypeId = assetTypeId, ClientFileName = originName }, null, length);
        }
    }
}
