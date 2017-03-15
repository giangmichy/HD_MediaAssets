using HD.Station.Areas.Systems.Models.AssetTypes;
using HD.Station.Areas.Systems.Models.Contents;
using HD.Station.Areas.Systems.Models.ContentMetadataProfiles;
using HD.Station.Areas.Systems.Models.ContentMetadataFields;
using HD.Station.Areas.Systems.Models.ContentMetadataFieldTypes;
using HD.Station.Areas.Systems.Models.ContentMetadataTypes;
using HD.Station.Areas.Contents.Models.MAM;
using HD.Station.Data.MediaAssets;
using HD.Station.Areas.Contents.Services;
using HD.Station.Security;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HD.Station.Areas.Systems.Models.MAM;

namespace HD.Station.Areas.Contents.Controllers
{
    [Area("Contents")]
    [Route("[area]/[controller]")]
    public class MAMController : Controller
    {

        public MAMBusiness Business { get; set; }

        public ILogger Logger { get; set; }

        public IAuthorizationService Authorizer { get; set; }

        public MAMController(MAMBusiness business, ILogger<MAMController> logger)
        {
            this.Business = business;
            this.Logger = logger;
        }

        [HttpGet("[action]")]
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("[action]")]
        public IActionResult MAM()
        {
            return View();
        }
        [HttpGet("[action]")]
        public IActionResult DetailForm()
        {
            var result = (from profile_field in Business.db.Query<ContentMetadataProfileField>()
                          orderby profile_field.OrderNumber
                          join field in Business.db.Query<ContentMetadataField>() on profile_field.ContentMetadataFieldId equals field.Id
                          join field_type in Business.db.Query<ContentMetadataFieldType>() on field.ContentMetadataFieldTypeId equals field_type.Id
                          select new ProfileFieldViewModel()
                          {
                              FieldName = field.Name,
                              FieldLable = field.Label,
                              HtmlTag = field_type.HtmlTag,
                              OrderNumber = profile_field.OrderNumber,
                              Visible = profile_field.Visible,
                              Enable = profile_field.Enable,
                              Searchable = profile_field.Searchable,
                              Sortable = profile_field.Sortable
                          }).ToList();
            var model = new DetailFormViewModel();
            foreach (var feild in result)
            {
                model.Contents += "<div class='col-md-2' >" + feild.FieldLable +  " <" + feild.HtmlTag  + " name='" + feild.FieldName + "' value='" + feild.Value + "' class='form-control'/> </div>";
            }
            return View(model);
        }

        [HttpGet("[action]")]
        public IActionResult ContentForm()
        {
            var result = (from metadata_value in Business.db.Query<ContentMetadataValue>()
                              //join content in Business.db.Query<Content>() on metadata_value.Content equals Content.Id
                          join field in Business.db.Query<ContentMetadataField>() on metadata_value.ContentMetadataFieldId equals field.Id
                          join field_type in Business.db.Query<ContentMetadataFieldType>() on field.ContentMetadataFieldTypeId equals field_type.Id
                          select new ValueFieldViewModel()
                          {
                              Value = metadata_value.Value,
                              //Duration = content.Duration,
                              //ContentName = content.Name,
                              FieldName = field.Name,
                              HtmlTag = field_type.HtmlTag

                          }).ToList();
            var model = new ContentFormViewModel();

            foreach (var value_type in result)
            {
                model.ContentDetail += "<div class='col-md-2' >" + value_type.FieldName + " <" + value_type.HtmlTag + " name='" + value_type.FieldName + "' value='" + value_type.Value + "' class='form-control'/> </div>";
            }
            return View(model);
        }
    }
}