using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using HD.MediaAssets.Web.Services;
using HD.MediaAssets.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.MediaAssets.ApplicationCore.Entities;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using HD.MediaAssets.ApplicationCore.Entities.Storage;
using HD.MediaAssets.Web.ContentMetadata.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace HD.MediaAssets.Web.Features.Manage
{
    [Area("MAM")]
    [Authorize]
    public class ContentMetadataController : Controller
    {
        private Business _business;        
        public ContentMetadataController(IOptions<ConfigClass> options)
        {           
            _business = new Business(options);
        }
        [HttpGet]
        public IActionResult Index()
        {
            var data = _business.GetAllMetadataInfo();
            var vM = new List<ContentMetadataInfoViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new ContentMetadataInfoViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Label = temp.Label,
                    Description = temp.Description,
                    ContentMetadataTypeId = temp.ContentMetadataTypeId,
                    ContentMetadataTypeName = temp.ContentMetadataTypeId == null ? "" : _business.GetMetadataType((Guid)temp.ContentMetadataTypeId).Name,
                    DefaultValue = temp.DefaultValue,
                    TagAttributes = temp.TagAttributes,
                    EnumType = temp.EnumType,
                    Disabled = temp.Disabled,
                    SqlValueOption = temp.SqlValueOption,
                    SqlValueSet = temp.SqlValueSet,
                    IsContentField = temp.IsContentField
                });
            }
            return View(vM);
        }        
    }
}