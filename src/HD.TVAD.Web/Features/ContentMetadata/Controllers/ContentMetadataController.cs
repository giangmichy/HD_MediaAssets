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
        private IContentMetadataInfoService _contentMetadataInfoService;
        private IContentMetadataValueService _contentMetadataValueService;
        private IContentMetadataService _contentMetadataService;
        private IContentMetadataTypeService _contentMetadataTypeService;
        public ContentMetadataController(IOptions<ConfigClass> options, IContentMetadataInfoService contentMetadataInfoService,
            IContentMetadataService contentMetadataService, IContentMetadataValueService contentMetadataValueService, IContentMetadataTypeService contentMetadataTypeService)
        {
            _business = new Business(options);
            _contentMetadataInfoService = contentMetadataInfoService;
            _contentMetadataService = contentMetadataService;
            _contentMetadataValueService = contentMetadataValueService;
            _contentMetadataTypeService = contentMetadataTypeService;
        }
        #region View        
        [HttpGet]
        public IActionResult Index()
        {
            var data = _contentMetadataInfoService.GetAll();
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
                    ContentMetadataTypeName = temp.ContentMetadataTypeId == null ? "" : temp.ContentMetadataType.Name,
                    DefaultValue = temp.DefaultValue,
                    TagAttributes = temp.TagAttributes,
                    EnumType = temp.EnumType,
                    Disabled = temp.Disabled,
                    SqlValueOption = temp.SqlValueOption,
                    SqlValueSet = temp.SqlValueSet,
                    IsContentField = temp.IsContentField,
                    PartialName = temp.PartialName,
                    Prompt = temp.Prompt
                });
            }
            return View(vM);
        }
        [HttpGet]
        public ActionResult CreateContentMetadataTypeView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateContentMetadataInfoView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateContentMetadataView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult CreateContentMetadataValueView()
        {
            return View();
        }
        [HttpGet]
        public ActionResult EditContentMetadataValueView(Guid Id)
        {
            var dataModel = _contentMetadataValueService.Get(Id).FirstOrDefault();
            var viewModel = new ContentMetadataValueViewModel
            {
                Id = Id,
                Label = dataModel.Label,
                Value = dataModel.Value,
                Description = dataModel.Description,
                ContentMetadataInfoId = dataModel.ContentMetadataInfoId,
                ContentMetadataInfoName = dataModel.ContentMetadataInfo.Name,
                ParentId = dataModel.ParentId,
                ParentName = dataModel.ParentContentMetadataVal.Label
            };
            return View(viewModel);
        }
        [HttpGet]
        public ActionResult EditContentMetadataInfoView(Guid Id)
        {
            var dataModel = _contentMetadataInfoService.Get(Id).FirstOrDefault();
            var viewModel = new ContentMetadataInfoViewModel
            {
                Id = Id,
                Name = dataModel.Name,
                Label = dataModel.Label,
                Prompt = dataModel.Prompt,
                Description = dataModel.Description,
                ContentMetadataTypeId = dataModel.ContentMetadataTypeId,
                ContentMetadataTypeName = dataModel.ContentMetadataTypeId == null ? "" : dataModel.ContentMetadataType.Name,
                DefaultValue = dataModel.DefaultValue,
                TagAttributes = dataModel.TagAttributes,
                Disabled = dataModel.Disabled,
                SqlValueOption = dataModel.SqlValueOption,
                SqlValueSet = dataModel.SqlValueSet,
                EnumType = dataModel.EnumType,
                IsContentField = dataModel.IsContentField,
                PartialName = dataModel.PartialName
            };
            return View(viewModel);
        }
        [HttpGet]
        public ActionResult EditContentMetadataTypeView(Guid Id)
        {
            var dataModel = _contentMetadataTypeService.Get(Id).FirstOrDefault();
            var viewModel = new ContentMetadataTypeViewModel
            {
                Id = Id,
                Name = dataModel.Name,
                Description = dataModel.Description,
                HtmlTag = dataModel.HtmlTag
            };
            return View(viewModel);
        }
        [HttpGet]
        public ActionResult EditContentMetadataView(Guid Id)
        {
            var dataModel = _contentMetadataService.Get(Id).FirstOrDefault();
            var viewModel = new ContentMetadataViewModel
            {
                Id = Id,
                ContentMetadataInfoId = dataModel.ContentMetadataInfoId,
                ContentMetadataInfoName = dataModel.ContentMetadataInfo.Name,
                ContentMetadataValueId = dataModel.ContentMetadataValueId,
                ContentMetadataValueLabel = dataModel.ContentMetadataValue.Label,
                ContentId = dataModel.ContentId,
                ContentName = "",
                RawValue = dataModel.RawValue
            };
            return View(viewModel);
        }

        [HttpPost]
        public List<ContentMetadataInfoViewModel> GetAllContentMetadataInfo()
        {
            var data = _contentMetadataInfoService.GetAll();
            var vM = new List<ContentMetadataInfoViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new ContentMetadataInfoViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Label = temp.Label,
                    Prompt = temp.Prompt,
                    Description = temp.Description,
                    ContentMetadataTypeId = temp.ContentMetadataTypeId,
                    ContentMetadataTypeName = temp.ContentMetadataTypeId == null ? "" : temp.ContentMetadataType.Name,
                    DefaultValue = temp.DefaultValue,
                    TagAttributes = temp.TagAttributes,
                    Disabled = temp.Disabled,
                    SqlValueOption = temp.SqlValueOption,
                    SqlValueSet = temp.SqlValueSet,
                    EnumType = temp.EnumType,
                    IsContentField = temp.IsContentField,
                    PartialName = temp.PartialName
                });
            }
            return vM;
        }
        [HttpPost]
        public List<ContentMetadataValueViewModel> GetAllContentMetadataValue()
        {
            var data = _contentMetadataValueService.GetAll();
            var vM = new List<ContentMetadataValueViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new ContentMetadataValueViewModel
                {
                    Id = temp.Id,
                    Label = temp.Label,
                    Value = temp.Value,
                    Description = temp.Description,
                    ContentMetadataInfoId = temp.ContentMetadataInfoId,
                    ContentMetadataInfoName = temp.ContentMetadataInfoId == null ? "" : temp.ContentMetadataInfo.Name,
                    ParentId = temp.ParentId,
                    ParentName = temp.ParentId == null ? "" : temp.ParentContentMetadataVal.Value
                });
            }
            return vM;
        }
        [HttpPost]
        public List<ContentMetadataViewModel> GetAllContentMetadata()
        {
            var data = _contentMetadataService.GetAll();
            var vM = new List<ContentMetadataViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new ContentMetadataViewModel
                {
                    Id = temp.Id,
                    ContentMetadataInfoId = temp.ContentMetadataInfoId,
                    ContentMetadataInfoName = temp.ContentMetadataInfo.Name,
                    ContentMetadataValueId = temp.ContentMetadataValueId,
                    ContentMetadataValueLabel = temp.ContentMetadataValue.Label,
                    ContentId = temp.ContentId,
                    RawValue = temp.RawValue,
                    ContentName = ""
                });
            }
            return vM;
        }
        [HttpPost]
        public List<ContentMetadataTypeViewModel> GetAllContentMetadataType()
        {
            var data = _contentMetadataTypeService.GetAll();
            var vM = new List<ContentMetadataTypeViewModel>();
            foreach (var temp in data)
            {
                vM.Add(new ContentMetadataTypeViewModel
                {
                    Id = temp.Id,
                    Name = temp.Name,
                    Description = temp.Description,
                    HtmlTag = temp.HtmlTag
                });
            }
            return vM;
        }
        #endregion

        #region Create
        [HttpPost]
        public async Task<IActionResult> CreateContentMetadataType(ContentMetadataTypeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = new ContentMetadataType()
                {
                    Name = viewModel.Name,
                    Description = viewModel.Description,
                    HtmlTag = viewModel.HtmlTag
                };

                try
                {
                    var result = await _contentMetadataTypeService.Create(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Created!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateContentMetadataInfo(ContentMetadataInfoViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = new ContentMetadataInfo()
                {
                    Prompt = viewModel.Prompt,
                    TagAttributes = viewModel.TagAttributes,
                    Name = viewModel.Name,
                    Description = viewModel.Description,
                    ContentMetadataTypeId = viewModel.ContentMetadataTypeId,
                    DefaultValue = viewModel.DefaultValue,
                    IsContentField = viewModel.IsContentField,
                    Disabled = viewModel.Disabled,
                    EnumType = viewModel.EnumType,
                    Label = viewModel.Label,
                    PartialName = viewModel.PartialName,
                    SqlValueOption = viewModel.SqlValueOption,
                    SqlValueSet = viewModel.SqlValueSet
                };

                try
                {
                    var result = await _contentMetadataInfoService.Create(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Created!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateContentMetadataValue(ContentMetadataValueViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = new ContentMetadataValue()
                {
                    Label = viewModel.Label,
                    ContentMetadataInfoId = (Guid)viewModel.ContentMetadataInfoId,
                    Description = viewModel.Description,
                    ParentId = viewModel.ParentId,
                    Value = viewModel.Value
                };

                try
                {
                    var result = await _contentMetadataValueService.Create(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Created!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateContentMetadata(ContentMetadataViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var dataModel = new ApplicationCore.Entities.ContentMetadata()
                {
                    ContentMetadataValueId = (Guid)viewModel.ContentMetadataValueId,
                    ContentMetadataInfoId = (Guid)viewModel.ContentMetadataInfoId,
                    RawValue = viewModel.RawValue,
                    ContentId = viewModel.ContentId
                };

                try
                {
                    var result = await _contentMetadataService.Create(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Created!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        #endregion

        #region Update
        [HttpPost]
        public async Task<IActionResult> UpdateContentMetadataType(ContentMetadataTypeViewModel viewModel)
        {
            var dataModel = await _contentMetadataTypeService.Get((Guid)viewModel.Id).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.Description = viewModel.Description;
            dataModel.HtmlTag = viewModel.HtmlTag;


            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _contentMetadataTypeService.Update(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Updated!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateContentMetadataInfo(ContentMetadataInfoViewModel viewModel)
        {
            var dataModel = await _contentMetadataInfoService.Get((Guid)viewModel.Id).FirstOrDefaultAsync();

            dataModel.Name = viewModel.Name;
            dataModel.Label = viewModel.Label;
            viewModel.Prompt = viewModel.Prompt;
            dataModel.Description = viewModel.Description;
            dataModel.ContentMetadataTypeId = viewModel.ContentMetadataTypeId;
            dataModel.DefaultValue = viewModel.DefaultValue;
            dataModel.TagAttributes = viewModel.TagAttributes;
            dataModel.Disabled = viewModel.Disabled;
            dataModel.SqlValueOption = viewModel.SqlValueOption;
            dataModel.SqlValueSet = viewModel.SqlValueSet;
            dataModel.EnumType = viewModel.EnumType;
            dataModel.IsContentField = viewModel.IsContentField;
            dataModel.PartialName = viewModel.PartialName;

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _contentMetadataInfoService.Update(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Updated!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateContentMetadataValue(ContentMetadataValueViewModel viewModel)
        {
            var dataModel = await _contentMetadataValueService.Get((Guid)viewModel.Id).FirstOrDefaultAsync();

            dataModel.Label = viewModel.Label;
            dataModel.Value = viewModel.Value;
            dataModel.Description = viewModel.Description;
            dataModel.ContentMetadataInfoId = (Guid)viewModel.ContentMetadataInfoId;
            dataModel.ParentId = (Guid)viewModel.ParentId;

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _contentMetadataValueService.Update(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Updated!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateContentMetadata(ContentMetadataViewModel viewModel)
        {
            var dataModel = await _contentMetadataService.Get((Guid)viewModel.Id).FirstOrDefaultAsync();

            dataModel.ContentMetadataInfoId = viewModel.ContentMetadataInfoId;
            dataModel.ContentMetadataValueId = viewModel.ContentMetadataValueId;
            dataModel.RawValue = viewModel.RawValue;
            dataModel.ContentId = viewModel.ContentId;

            if (ModelState.IsValid)
            {
                try
                {
                    var result = await _contentMetadataService.Update(dataModel);

                    if (result > 0)
                        return Json(new JsonResponse("OK", "Updated!"));
                    else
                        return Json(new JsonResponse("ERROR", "Fail!"));
                }
                catch (Exception)
                {
                    throw;
                }
            }
            else
            {
                return Json(ModelState);
            }
        }
        #endregion

        #region Delete

        #endregion
    }
}