using HD.Station.Content.Core.Data;
using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Data;
using HD.TVAD.Web.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Content.Features.MAM.Content.Business
{
    public class EvidenceBusiness
    {
        private readonly IOptions<Settings> _settings;        
        private IContentService _contentService;
        private IMediaAssetService _mediaAssetService;        
        private readonly IHostingEnvironment _hostingEnvironment;        
        public EvidenceBusiness(IContentService assetService, IMediaAssetService storageService, 
             IHostingEnvironment hostingEnvironment, IOptions<Settings> settings)
        {           
            _contentService = assetService;            
            _mediaAssetService = storageService;              
            _hostingEnvironment = hostingEnvironment;
            _settings = settings;
        }
        public async Task<List<Channel>> GetAllChannel()
        {
            var data = await _contentService.GetAllChannelsAsync().ToListAsync();                      
            return data;
        }
        public async Task<List<EvidenceViewModel>> GetEvidences(Guid channelId, DateTimeOffset recordTime)
        {
            var channel = await _contentService.GetChannelAsync(channelId);
            var lstEnvidence = await _contentService.GetAllEvidencesAsync().Where(a => a.ChannelId == channelId && a.RecordTime.Date == recordTime.Date).ToListAsync();
            var lstAssetId = lstEnvidence.Select(a => a.AssetId).ToList();
            var lstAssetIsEvidence = new List<EvidenceViewModel>();
            var rootEvidencePath = await GetEvidencePath(_settings.Value.AppSettings.AssetTypeEvidenceId);
            foreach (var evidence in lstEnvidence)
            {
                if (evidence.AssetTypeId == _settings.Value.AppSettings.AssetTypeEvidenceId)
                {
                    var asset = await _mediaAssetService.GetAssetAsync(evidence.AssetId);
                    lstAssetIsEvidence.Add(new EvidenceViewModel
                    {
                        Id = evidence.Id,
                        ChannelId = channelId,
                        ChannelName = channel.TimeBandBaseName,
                        AssetId = evidence.AssetId,
                        MediaAssetId = asset.MediaAssetId,
                        AssetName = evidence.AssetName,
                        FileName = evidence.FileName,
                        Path = Path.Combine(rootEvidencePath, asset.Path),
                        RecordTime = evidence.RecordTime,
                        UploadedDate = (DateTimeOffset)asset.UploadedDate
                    });
                }
            }
            return lstAssetIsEvidence;
        }       
        
        public async Task<string> GetEvidencePath(Guid assetTypeId)
        {
            var assetTypePath = (await _mediaAssetService.GetAssetTypeAsync(assetTypeId)).DefaultPath;
            assetTypePath = assetTypePath == null ? "" : assetTypePath;
            var _storageLocationId = (await _mediaAssetService.GetAssetTypeAsync(assetTypeId)).StorageLocationId;
            var storageLocationAccessPath = (await _mediaAssetService.GetStorageLocationAsync(_storageLocationId)).Path;
            return Path.Combine(storageLocationAccessPath, assetTypePath);
        }
    }
}
