using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using HD.TVAD.Web.Services;
using HD.TVAD.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.TVAD.ApplicationCore.Entities;

using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using HD.TVAD.Web.Features.Manager;
using Microsoft.Extensions.Options;

namespace HD.TVAD.Web.Features.MAM
{
    [Area("MAM")]
    public class ImportDocsController : MAMController
    {
        private readonly IOptions<Settings> _settings;
        private Station.MediaAssets.IMediaAssetService _mediaAssetService;
        private IContentService _contentService;
        private IContentDocumentService _contentDocumentService;
        public ImportDocsController(IOptions<Settings> settings, Station.MediaAssets.IMediaAssetService mediaAssetService,
            IContentService contentService,
            IContentDocumentService contentDocumentService)
        {
            _settings = settings;
            _mediaAssetService = mediaAssetService;
            _contentService = contentService;
            _contentDocumentService = contentDocumentService;
        }
        [HttpGet]
        public IActionResult Index(Guid contentId)
        {
            var model = new ContentViewModel
            {
                Id = contentId
            };
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllContentHasDocsAsync([DataSourceRequest]DataSourceRequest request)
        {
            var content = _contentService.GetAll();
            var lstVm = content
                .Select(c => new ContentViewModel()
                {
                    Id = c.Id,
                    Code = c.Code,
                    ProducerId = c.ProducerId,
                    ProducerName = c.ProducerId.HasValue ? c.Producer.Name : "",
                    ProductName = c.ProductName,
                    ProductModel = c.ProductModel,
                    TypeId = c.TypeId,
                    TypeName = c.Type.Name,
                    RegisterId = c.RegisterId,
                    RegisterName = c.RegisterId.HasValue ? c.Register.Name : "",
                    ProductGroupId = c.ProductGroupId,
                    ProductGroupName = c.ProductGroupId.HasValue ? c.ProductGroup.Name : "",
                    CreateTime = c.CreateTime
                }).OrderBy(c => c.CreateTime);
            var dataSourceResult = await lstVm.ToDataSourceResultAsync(request);

            return Json(dataSourceResult);
        }
        [HttpGet]
        public IActionResult Detail(Guid id, Guid lastContentId)
        {
            var viewModel = new ContentViewModel()
            {
                Id = id,
                LastProductModel = lastContentId
            };
            return View(viewModel);
        }
        [HttpGet]
        public async Task<List<Station.MediaAssets.Models.AssetVM>> GetAllDocsAssetForContentAsync(Guid contentId)
        {
            try
            {
                return await _mediaAssetService.LstAssetByTypeIdAsync(contentId, _settings.Value.AppSettings.AssetTypeDocsId);
            }
            catch
            {
                return new List<Station.MediaAssets.Models.AssetVM>();
            }
        }
        [HttpPost]
        public async Task<int> AddContentDocument(ContentDocumentViewModel viewModel)
        {
            try
            {
                var result = 0;
                foreach (var data in viewModel.LstAssetId)
                {
                    result = await _contentDocumentService.Create(new ContentDocument
                    {
                        ContentId = viewModel.ContentId,
                        AssetId = data,
                        TypeId = _settings.Value.AppSettings.DocTypeId
                    });
                }
                return result;
            }
            catch
            {
                return -1;
            }
        }
    }
}