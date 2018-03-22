using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System;
using HD.TVAD.Web.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Hosting;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using System.Threading.Tasks;
using HD.Station.MediaAssets;
using HD.Station.Content.Features.MAM.Content.Business;
using HD.Station.Content.Features.MAM.Shared;
using HD.Station.Content.Core.Data;

namespace HD.Station.Content.Features.MAM.Evidence
{
    [Area("MAM")]    
    public class EvidenceController : MAMController
    {
        private EvidenceBusiness _evidenceBusiness;

        public EvidenceController(IContentService channelService, IMediaAssetService assetService,
            IHostingEnvironment hostingEnvironment, IOptions<Settings> settings)
        {            
          
            _evidenceBusiness = new EvidenceBusiness(channelService, assetService, hostingEnvironment, settings);
        }
        public IActionResult Index()
        {            
            return View();
        }
        [HttpGet]
        public async Task<List<EvidenceViewModel>> GetAllEvidenceAsync(Guid channelId, DateTimeOffset date)
        {
            var vM = await _evidenceBusiness.GetEvidences(channelId, date);
            return vM;
        }
        [HttpGet]
        public async Task<List<Channel>> GetAllChannel()
        {
            var vM = await _evidenceBusiness.GetAllChannel();
            return vM;
        }
    }
}