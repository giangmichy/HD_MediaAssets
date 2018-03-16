using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HD.Station.Content.Models;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;
using HD.Station.Content.Features.MAM.Content.Business;
using HD.Station.WebComponents.Fieldset;
using HD.Workflow.Data;
using HD.Station.Content.Features.MAM.Shared;
using HD.Station.Content.Core.Data;

namespace HD.Station.Content.Features.MAM.Contents
{
    //[Area("MAM")]
    //public class ContentController : MAMController
    //{
    //    private readonly IOptions<Settings> _settings;
    //    private IContentService _contentService;
    //    private FileBusiness _fileBusiness;

    //    private MetadataServiceProvider DataProvider;
    //    private readonly UserManager<User> _userManager;

    //    public ContentController(
    //        IOptions<Settings> settings,
    //        MetadataServiceProvider contentMetadataDataProvider,
    //        IHostingEnvironment hostingEnvironment, WorkflowDataProvider workflowDataProvider,
    //        UserManager<User> userManager,
    //        IContentService mediaAssetBusiness
    //        )
    //    {
    //        _settings = settings;
    //        DataProvider = contentMetadataDataProvider;
    //        _fileBusiness = new FileBusiness(hostingEnvironment, workflowDataProvider, mediaAssetBusiness);
    //        _userManager = userManager;
    //        _contentService = mediaAssetBusiness;
    //    }
    //    [HttpGet]
    //    public IActionResult Index()
    //    {
    //        return View();
    //    }
    //    [HttpGet]
    //    public async Task<IActionResult> GetAllAssetForGridAsync([DataSourceRequest]DataSourceRequest request)
    //    {
    //        var assets = _contentService.GetAllContentsAsync()
    //            .ToIQueryableViewModel();

    //        var dataSourceResult = await assets.ToDataSourceResultAsync(request);

    //        return Json(dataSourceResult);
    //    }
    //    [HttpGet]
    //    public async Task<IActionResult> GetAssetByCodeAPIAsync(string assetCode)
    //    {
    //        try
    //        {
    //            var asset = await _contentService.FindByCodeAsync(assetCode);
    //            if (asset != null)
    //            {
    //                var assetViewModel = asset.ToViewModel();

    //                return Json(new ResponseJsonResult()
    //                {
    //                    Succeeded = true,
    //                    Data = assetViewModel,
    //                    Message = "",
    //                });

    //            }
    //            else
    //            {
    //                throw new Exception("Not exist code!");
    //            }


    //        }
    //        catch (Exception ex)
    //        {
    //            return Json(new ResponseJsonResult()
    //            {
    //                Succeeded = false,
    //                Message = ex.Message,
    //            });
    //        }
    //    }
    //    [HttpGet]
    //    public async Task<IActionResult> ExistCode(string assetCode)
    //    {
    //        try
    //        {
    //            var asset = await _contentService.FindByCodeAsync(assetCode);
    //            if (asset != null)
    //                return Json(true);
    //            return Json(false);
    //        }
    //        catch (Exception)
    //        {
    //            throw;
    //        }
    //    }
    //    [HttpGet]
    //    public async Task<IActionResult> PreviewAndApproveAsync(Guid contentId)
    //    {
    //        try
    //        {
    //            var content = await _contentService.GetContentAsync(contentId);
    //            if (content != null)
    //            {
    //                var model = new PreviewAndApproveViewModel()
    //                {
    //                    ContentId = contentId,
    //                    AssetVMs = await GetAllAssetForContentAsync(contentId, _settings.Value.AppSettings.AssetTypeTVCId),
    //                    ProviderId = _settings.Value.AppSettings.ProviderId,
    //                    WorkflowId = await _fileBusiness.GetWorkflowId(contentId)
    //                };

    //                return View(model);
    //            }
    //            else
    //            {
    //                throw new NullReferenceException();
    //            }

    //        }
    //        catch (Exception)
    //        {
    //            throw;
    //        }
    //    }
    //    [HttpGet]
    //    public IActionResult Create(Guid lastContentId)
    //    {
    //        var assetCreateViewModel = new ContentCreateViewModel()
    //        {
    //            LastAssetId = lastContentId,
    //        };
    //        return View(assetCreateViewModel);
    //    }
    //    [HttpGet]
    //    public IActionResult Detail(Guid id)
    //    {
    //        var viewModel = new ContentViewModel()
    //        {
    //            Id = id,
    //        };
    //        return View(viewModel);
    //    }
    //    [HttpGet]
    //    public IActionResult Edit(Guid id)
    //    {
    //        var viewModel = new ContentViewModel
    //        {
    //            Id = id,
    //        };
    //        return View(viewModel);
    //    }
    //    [HttpPost]
    //    public async Task<IActionResult> DeleteAsync(Guid id)
    //    {
    //        try
    //        {
    //            var asset = await _contentService.GetContentAsync(id);
    //            var result = await _contentService.DeleteContentAsync(asset);
    //            return JsonResponse(result == OperationResult.Success ? 1 : 0, ActionType.Delete);

    //        }
    //        catch (Exception)
    //        {
    //            throw;
    //        }
    //    }
    //    [HttpPost]
    //    public async Task<IActionResult> UpdateMetadata([FromForm]Guid? id)
    //    {
    //        try
    //        {
    //            var profileId = _settings.Value.AppSettings.ProfileId;

    //            var start = DateTime.Now;
    //            var formData = HttpContext.Request.Form;
    //            var contentCode = formData["Code"].FirstOrDefault();
    //            if (contentCode == null)
    //                throw new Exception("Code is empty!");

    //            if (!id.HasValue) // create
    //            {
    //                if (await _contentService.ExistCodeAsync(contentCode))
    //                    throw new Exception($"Exist code {contentCode}!");

    //                var sqlOperationResult = await DataProvider.SetValuesAsync(Guid.Parse(profileId), Guid.Empty, formData);
    //                var result = sqlOperationResult["Main"];
    //                if (result.Succeeded)
    //                {
    //                    var user = await _userManager.GetUserAsync(User);

    //                    return Json(new UpdateContentJsonResult()
    //                    {
    //                        Id = result.Id,
    //                        Succeeded = result.Succeeded,
    //                        Message = "Created",
    //                        DebugMessage = result.Message,
    //                    });
    //                }
    //                else
    //                {
    //                    return Json(new UpdateContentJsonResult()
    //                    {
    //                        Id = result.Id,
    //                        Succeeded = result.Succeeded,
    //                        Message = "Something wrong!",
    //                        DebugMessage = result.Message,
    //                    });

    //                }
    //            }
    //            else // update
    //            {

    //                var content = await _contentService.GetContentAsync(id.Value);
    //                if (content == null)
    //                    throw new Exception("Not exist content!");
    //                if (content.Code != contentCode) // change code
    //                {
    //                    if (await _contentService.ExistCodeAsync(contentCode))
    //                        throw new Exception($"Exist code {contentCode}!");
    //                }

    //                var sqlOperationResult = await DataProvider.SetValuesAsync(Guid.Parse(profileId), id.Value, formData);
    //                var result = sqlOperationResult["Main"];
    //                if (result.Succeeded)
    //                {
    //                    return Json(new UpdateContentJsonResult()
    //                    {
    //                        Id = result.Id,
    //                        Succeeded = result.Succeeded,
    //                        Message = "Updated",
    //                        DebugMessage = result.Message,
    //                    });
    //                }
    //                else
    //                {
    //                    return Json(new UpdateContentJsonResult()
    //                    {
    //                        Id = result.Id,
    //                        Succeeded = result.Succeeded,
    //                        Message = "Something wrong!",
    //                        DebugMessage = result.Message,
    //                    });

    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return Json(new UpdateContentJsonResult()
    //            {
    //                Succeeded = false,
    //                Message = ex.Message,
    //            });
    //        }

    //    }

    //    [HttpGet]
    //    public async Task<ActionResult> ViewDoc(Guid contentId)
    //    {
    //        try
    //        {
    //            var content = await _contentService.GetContentAsync(contentId);
    //            var lstAsset = await _contentDocumentService.GetAll().Where(c => c.ContentId == contentId).Select(c => c.Asset).ToListAsync();
    //            var lstAssetVM = new List<Station.MediaAssets.Models.AssetVM>();
    //            foreach (var item in lstAsset)
    //            {
    //                lstAssetVM.Add(new Station.MediaAssets.Models.AssetVM
    //                {
    //                    Id = item.Id,
    //                    ContentId = item.ContentId,
    //                    Name = item.Name
    //                });
    //            }
    //            if (content != null)
    //            {
    //                lstAssetVM.AddRange(await _fileBusiness.GetLstAssetVM(contentId, _settings.Value.AppSettings.AssetTypeDocsId));
    //                var model = new PreviewAndApproveViewModel()
    //                {
    //                    ContentId = contentId,
    //                    AssetVMs = lstAssetVM,
    //                    ProviderId = _settings.Value.AppSettings.ProviderId,
    //                    WorkflowId = await _fileBusiness.GetWorkflowId(contentId)
    //                };

    //                return View(model);
    //            }
    //            else
    //            {
    //                throw new NullReferenceException();
    //            }

    //        }
    //        catch (Exception)
    //        {
    //            throw;
    //        }
    //    }
    //    [HttpGet]
    //    public async Task<List<Asset>> GetAllAssetForContentAsync(Guid contentId, Guid assetTypeId)
    //    {
    //        if (assetTypeId == _settings.Value.AppSettings.AssetTypeDocsId || assetTypeId == _settings.Value.AppSettings.AssetTypeLowresId)
    //        {
    //            if (assetTypeId == _settings.Value.AppSettings.AssetTypeDocsId)
    //            {
    //                var lstAsset = await _contentDocumentService.GetAll().Where(c => c.ContentId == contentId).Select(c => c.Asset).ToListAsync();
    //                var lstAssetVM = new List<Asset>();
    //                foreach (var item in lstAsset)
    //                {
    //                    lstAssetVM.Add(new Asset
    //                    {
    //                        Id = item.Id,
    //                        ContentId = item.ContentId,
    //                        Name = item.Name,
    //                        UploadedDate = item.UploadedDate,
    //                        IsActivated = false
    //                    });
    //                }
    //                lstAssetVM.AddRange(await _fileBusiness.GetLstAssetVM(contentId, assetTypeId));
    //                return lstAssetVM;

    //            }
    //            return await _fileBusiness.GetLstAssetVM(contentId, assetTypeId);
    //        }
    //        else
    //        {
    //            var lstSD = await _fileBusiness.GetLstAssetVM(contentId, _settings.Value.AppSettings.AssetTypeTVCId);
    //            var lstHD = await _fileBusiness.GetLstAssetVM(contentId, _settings.Value.AppSettings.AssetTypeTVCHDId);
    //            return lstSD.Concat(lstHD).ToList();
    //        }

    //    }
    //    [HttpPost]
    //    public async Task<PreviewViewModel> GetLstPreviewObj(Guid assetId)
    //    {
    //        var lstPreviewUrl = await _fileBusiness.GetLstPreviewUrl(assetId);
    //        var vM = await _fileBusiness.GetMediaAssetVM(assetId);
    //        return new PreviewViewModel
    //        {
    //            LstPreviewUrl = lstPreviewUrl,
    //            MarkIn = vM.MarkIn,
    //            MarkOut = vM.MarkOut
    //        };
    //    }
    //    [HttpPost]
    //    public async Task<List<string>> GetLstDocsUrl(Guid assetId)
    //    {
    //        return await _fileBusiness.GetLstDocsUrl(assetId);
    //    }
    //    [HttpPost]
    //    public async Task<OperationResult> SetAssetActive(Asset contentActiveAsset)
    //    {
    //        return await _fileBusiness.SetAssetActive(contentActiveAsset);
    //    }
    //    //[HttpPost]
    //    //public async Task<int> DeleteAsset(Guid id)
    //    //{
    //    //    return await _fileBusiness.DeleteAsset(id);
    //    //}
    //    [HttpPost]
    //    public async Task<string> GenerateProductCode(Guid registerId)
    //    {
    //        var result = "";
    //        var register = await _contentService.GetRegisterAsync(registerId);
    //        var lstCode = await _contentService.GetAllContentsAsync().Where(a => a.Code.StartsWith(register.Code)).Select(a => a.Code).ToListAsync();
    //        var lstNumber = new List<int>();
    //        if (lstCode.Count > 0)
    //        {
    //            foreach (var code in lstCode)
    //            {
    //                var number = getNumber(code);
    //                if (number != "")
    //                    lstNumber.Add(int.Parse(number));
    //            }
    //            result = register.Code + (lstNumber.Max() + 1).ToString();
    //        }
    //        else result = register.Code + "1";
    //        return result;
    //    }
    //    [HttpPost]
    //    public async Task<OperationResult> SaveVideoCut(MediaAssetViewModel viewModel)
    //    {
    //        try
    //        {
    //            var data = await _contentService.GetContentAsync(viewModel.Id);
    //            //data.MarkIn = viewModel.MarkIn;
    //            //data.MarkOut = viewModel.MarkOut;
    //            var result = await _contentService.UpdateContentAsync(data);
    //            return OperationResult.Success;
    //        }
    //        catch
    //        {
    //            //return OperationResult.Failed();
    //            throw;
    //        }
    //    }
    //    private string getNumber(string str)
    //    {
    //        var number = Regex.Match(str, @"\d+").Value;

    //        return number;
    //    }
    //}
}