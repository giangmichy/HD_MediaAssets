using HD.Station.MediaAssets;
using HD.Station.MediaAssets.Core.Context;
using HD.Station.MediaAssets.Models;
using HD.Station.MediaAssets.Entities;
using HD.Station.MediaAssets.Services;
using HD.Workflow.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.MediaAssets.Data;
using HD.Station.MediaAssets.Core.Data;

namespace HD.Station.MediaAssets.Features.MAM.Content.Business
{
    public class FileBusiness
    {               
        private readonly IHostingEnvironment _hostingEnvironment;
        private WorkflowDataProvider _workflowDataProvider;
        private IMediaAssetService _mediaAssetService;
        private readonly IAssetService _assetService;

        public FileBusiness(IHostingEnvironment hostingEnvironment, WorkflowDataProvider workflowDataProvider,
            IMediaAssetService mediaAssetService, 
            IAssetService assetService)
        {
            _workflowDataProvider = workflowDataProvider;
            _mediaAssetService = mediaAssetService;            
            _hostingEnvironment = hostingEnvironment;
            _assetService = assetService;
        }
        public async Task<Guid> GetWorkflowId(Guid contentId)
        {
            var workflow = await _workflowDataProvider.GetMainWorkflowByExternalIdAsync(contentId);
            var workflowId = workflow != null ? workflow.Id : Guid.Empty;
            return workflowId;
        }
        public async Task<List<Core.Data.Asset>> GetLstAssetVM(Guid contentId, Guid AssetTypeId)
        {
            return await _mediaAssetService.LstAssetByTypeIdAsync(contentId, AssetTypeId);
        }
        public async Task<List<string>> GetLstPreviewUrl(Guid assetId)
        {
            return await _mediaAssetService.LstPreviewUrlAsync(assetId);
        }
        public async Task<Core.Data.MediaAsset> GetMediaAssetVM(Guid assetId)
        {
            return await _mediaAssetService.GetMediaAssetAsync(assetId);
        }
        public async Task<List<string>> GetLstDocsUrl(Guid assetId)
        {
            return await _mediaAssetService.LstDocsUrlAsync(assetId);
        }
        public async Task<OperationResult> SetAssetActive(Core.Data.Asset contentActiveAsset)
        {
            return await _mediaAssetService.ActiveAssetAsync(contentActiveAsset);
        }
        public async Task<int> DeleteAsset(Guid id)
        {
            try
            {
                var data = await _assetService.Get(id).FirstOrDefaultAsync();
                data.ContentId = null;
                return await _assetService.Update(data);
            }
            catch
            {
                return -1;
            }
        }
    }
}
