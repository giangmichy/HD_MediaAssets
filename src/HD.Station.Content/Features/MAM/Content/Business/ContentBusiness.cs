using HD.Station.Content.Core.Data;
using HD.Station.MediaAssets.Core.Data;
using HD.Station.MediaAssets;
using HD.Workflow.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HD.Station.Content.Features.MAM.Content.Business
{
    public class ContentBusiness
    {
        private readonly IHostingEnvironment _hostingEnvironment;
        private WorkflowDataProvider _workflowDataProvider;
        private IContentService _contentService;
        private IMediaAssetService _mediaAssetsService;

        public ContentBusiness(IHostingEnvironment hostingEnvironment, WorkflowDataProvider workflowDataProvider, IContentService contentService, IMediaAssetService mediaAssetService)
        {
            _workflowDataProvider = workflowDataProvider;
            _contentService = contentService;
            _mediaAssetsService = mediaAssetService;
            _hostingEnvironment = hostingEnvironment;
        }
        //public async Task<Guid> GetWorkflowId(Guid contentId)
        //{
        //    var workflow = await _workflowDataProvider.GetMainWorkflowByExternalIdAsync(contentId);
        //    var workflowId = workflow != null ? workflow.Id : Guid.Empty;
        //    return workflowId;
        //}
        public async Task<List<MediaAssets.Core.Data.Asset>> GetLstAssetVM(Guid contentId, Guid AssetTypeId)
        {
            return await _mediaAssetsService.LstAssetByTypeIdAsync(contentId, AssetTypeId);
        }
        public async Task<List<string>> GetLstPreviewUrl(Guid assetId)
        {
            return await _mediaAssetsService.LstPreviewUrlAsync(assetId);
        }
        public async Task<MediaAssets.Core.Data.MediaAsset> GetMediaAssetVM(Guid assetId)
        {
            return await _mediaAssetsService.GetMediaAssetAsync(assetId);
        }
        public async Task<List<string>> GetLstDocsUrl(Guid assetId)
        {
            return await _mediaAssetsService.LstDocsUrlAsync(assetId);
        }
        public async Task<OperationResult> SetAssetActive(MediaAssets.Core.Data.Asset contentActiveAsset)
        {
            return await _mediaAssetsService.ActiveAssetAsync(contentActiveAsset);
        }
        //public async Task<int> DeleteAsset(Guid id)
        //{
        //    try
        //    {
        //        var data = await _mediaAssetService.Get(id).FirstOrDefaultAsync();
        //        data.ContentId = null;
        //        return await _assetService.Update(data);
        //    }
        //    catch
        //    {
        //        return -1;
        //    }
        //}
    }
}
