using HD.Station.Content.Core.Data;
using HD.Workflow.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HD.Station.Content.Features.MAM.Content.Business
{
    public class FileBusiness
    {               
        private readonly IHostingEnvironment _hostingEnvironment;
        private WorkflowDataProvider _workflowDataProvider;
        private IContentService _mediaAssetService;
        
        public FileBusiness(IHostingEnvironment hostingEnvironment, WorkflowDataProvider workflowDataProvider, IContentService mediaAssetService)
        {
            _workflowDataProvider = workflowDataProvider;
            _mediaAssetService = mediaAssetService;            
            _hostingEnvironment = hostingEnvironment;           
        }
        public async Task<Guid> GetWorkflowId(Guid contentId)
        {
            var workflow = await _workflowDataProvider.GetMainWorkflowByExternalIdAsync(contentId);
            var workflowId = workflow != null ? workflow.Id : Guid.Empty;
            return workflowId;
        }
        public async Task<List<Asset>> GetLstAssetVM(Guid contentId, Guid AssetTypeId)
        {
            return await _mediaAssetService.LstAssetByTypeIdAsync(contentId, AssetTypeId);
        }
        public async Task<List<string>> GetLstPreviewUrl(Guid assetId)
        {
            return await _mediaAssetService.LstPreviewUrlAsync(assetId);
        }
        public async Task<MediaAsset> GetMediaAssetVM(Guid assetId)
        {
            return await _mediaAssetService.GetMediaAssetAsync(assetId);
        }
        public async Task<List<string>> GetLstDocsUrl(Guid assetId)
        {
            return await _mediaAssetService.LstDocsUrlAsync(assetId);
        }
        public async Task<OperationResult> SetAssetActive(Asset contentActiveAsset)
        {
            return await _mediaAssetService.ActiveAssetAsync(contentActiveAsset);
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
