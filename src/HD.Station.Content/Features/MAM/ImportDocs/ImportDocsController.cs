using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HD.TVAD.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Microsoft.Extensions.Options;
using HD.Station.MediaAssets.Core.Data;

namespace HD.Station.Content.Features.MAM
{
    [Area("MAM")]
    public class ImportDocsController : MAMController
    {
        private readonly IOptions<Settings> _settings;
        private MediaAssets.IMediaAssetService _mediaAssetService;
        private IContentService _contentService;
        public ImportDocsController(IOptions<Settings> settings, MediaAssets.IMediaAssetService mediaAssetService,
            IContentService contentService
           )
        {
            _settings = settings;
            _mediaAssetService = mediaAssetService;
            _contentService = contentService;
        }
        [HttpGet]
        public IActionResult Index(Guid contentId)
        {
            var model = new Core.Data.Content
            {
                Id = contentId
            };
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllContentHasDocsAsync([DataSourceRequest]DataSourceRequest request)
        {
            var lstVm = _contentService.GetAllContentsAsync();
            var dataSourceResult = await lstVm.ToDataSourceResultAsync(request);

            return Json(dataSourceResult);
        }
        [HttpGet]
        public IActionResult Detail(Guid id, Guid lastContentId)
        {
            var viewModel = new Core.Data.Content()
            {
                Id = id,
                LastProductModel = lastContentId
            };
            return View(viewModel);
        }
        [HttpGet]
        public async Task<List<Asset>> GetAllDocsAssetForContentAsync(Guid contentId)
        {
            try
            {
                return await _mediaAssetService.LstAssetByTypeIdAsync(contentId, _settings.Value.AppSettings.AssetTypeDocsId);
            }
            catch
            {
                return new List<Asset>();
            }
        }
        [HttpPost]
        public async Task<OperationResult> AddContentDocument(ContentDocumentViewModel viewModel)
        {
            try
            {
                OperationResult result = new OperationResult();
                foreach (var data in viewModel.LstAssetId)
                {
                    result = await _contentService.CreateContentDocumentAsync(new Core.Data.ContentDocument
                    {
                        ContentId = viewModel.ContentId,
                        AssetId = data,
                        TypeId = _settings.Value.AppSettings.DocTypeId
                    });
                }
                return result;
            }
            catch (Exception ex)
            {
                return OperationResult.Failed(ex);
            }
        }
    }
}