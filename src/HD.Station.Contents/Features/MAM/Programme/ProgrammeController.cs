using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Kendo.Mvc.UI;
using Kendo.Mvc.Extensions;
using HD.Station.Contents.Features.MAM.Shared;
using HD.Station.Contents.Data;
using HD.Station.Security;
using HD.Workflow;
using HD.Station.Contents.Stores;
using Microsoft.Extensions.Logging;
using System.Linq;
using HD.Station.Contents.Models;
using HD.Workflow.Data;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using Kendo.Mvc.Infrastructure.Implementation;

namespace HD.Station.Contents.Features.MAM.Programmes
{
    [Area("MAM")]
    public class ProgrammeController : MAMController
    {
        private IProgrammeManager _manager;
        private IWorkflowDiagramStore _workflowDiagramStore;
        private IProgrammeWorkflowStore _programmeWorkflowStore;
        private IProgramChannelStore _programChannelStore;
        private IProgrammeGenreStore _programmeGenreStore;
        private IProgrammeGroupManager _programmeGroupManager;

        private ILogger _logger;
        ContentOptions _contentOptions;
        public ProgrammeController(IProgrammeManager manager,
            IWorkflowDiagramStore workflowDiagramStore,
            IProgrammeWorkflowStore programmeWorkflowStore,
            IProgrammeGenreStore programmeGenreStore,
            IProgramChannelStore programChannelStore,
            ILogger<ProgrammeController> logger,
            IOptions<ContentOptions> contentOptions,
            IProgrammeGroupManager programmeGroupManager
            )
        {
            _programmeWorkflowStore = programmeWorkflowStore;
            _manager = manager;
            _workflowDiagramStore = workflowDiagramStore;
            _programmeGenreStore = programmeGenreStore;
            _programChannelStore = programChannelStore;
            _logger = logger;
            _contentOptions = contentOptions.Value;
            _programmeGroupManager = programmeGroupManager;
        }
        [HttpGet]
        public async Task<IActionResult> IndexAsync([FromServices] IChannelManager channelManager, Guid? channelId = null, Guid? programmeGroupId = null)
        {
            var channels = channelManager.GetAvailableChannelAsync();
            ViewBag.Channels = channels;
            ViewBag.ChannelId = channelId;
            var programmeGroups = (await _programmeGroupManager.QueryAsync()).ToList();
            ViewBag.ProgrammeGroups = programmeGroups;
            ViewBag.ProgrammeGroupId = programmeGroupId;
            return View();
        }

        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public async Task<IActionResult> GetAllAsync([FromServices] IProgramChannelStore programChannel,
            [FromServices] IProgrammeWorkflowStore programmeWorkflowStore,
            [DataSourceRequest] DataSourceRequest request, bool includeDisabled = false,
            bool orderByWorkflowAttached = false, Guid? workflowId = null, Guid? channelId = null, string filterText = null, Guid? programmeGroupId = null)
        {
            var programmeIds = Array.Empty<Guid>();
            if (orderByWorkflowAttached && workflowId.HasValue)
            {
                programmeIds = _programmeWorkflowStore.Query().Where(a => a.WorkflowDiagramId == workflowId).Select(a => a.ProgrammeId).ToArray();
            }
            var programmes = (await _manager.GetAllAsync())

                .Where(a => string.IsNullOrEmpty(filterText) || a.Name.Contains(filterText) || a.Code.Contains(filterText) || a.Description.Contains(filterText))
                .Where(a => includeDisabled || !a.Disabled);

            if (channelId.HasValue)
            {
                programmes = programmes.Where(p => p.ProgrammeChannels.Any(pc => pc.ChannelId == channelId.Value));
            }
            if (programmeGroupId.HasValue)
            {
                programmes = programmes.Where(p => p.ProgrammeGroupId == programmeGroupId);
            }
            programmes = programmes.OrderBy(a => a.Name);
            var programmeIdsC = programmeIds.Length;
            if (programmeIdsC > 0)
            {
                programmes = programmes.ToList().OrderBy(a => (programmeIds.IndexOf(a.Id) == -1) ? (programmeIdsC + 1) : 0).AsQueryable();
            }
            var rs = programmes.ToDataSourceResult(request);
            var data = rs.Data.OfType<Programme>();
            var pIds = data.Select(p => p.Id).ToArray();
            var pChannels = programChannel.Query().Where(p => pIds.Contains(p.ProgrammeId))
                .Select(p => new { p.ProgrammeId, p.ChannelId, ChanneName = p.Channel.Name }).ToList();

            var pWorkflows = programmeWorkflowStore.Query().Where(p => pIds.Contains(p.ProgrammeId))
                .Select(p => new { p.ProgrammeId, p.WorkflowDiagramId, WorkflowDiagramName = p.WorkflowDiagram.Name })
                .ToList();

            rs.Data = data.Select(p => new ProgrammeGridViewModel
            {
                Code = p.Code,
                Color = p.Color,
                CreatedDate = p.CreatedDate,
                CreatedUser = p.CreatedUser,
                Description = p.Description,
                Disabled = p.Disabled,
                Duration = p.Duration,
                ModifiedDate = p.ModifiedDate,
                ModifiedUser = p.ModifiedUser,
                Id = p.Id,
                Name = p.Name,
                ChannelsName = string.Join(", ", pChannels.Where(pc => pc.ProgrammeId == p.Id).Select(pc => pc.ChanneName).ToArray()),
                ProgrammeChannels = pChannels.Where(pc => pc.ProgrammeId == p.Id).Select(pc => new RefModel
                {
                    Id = pc.ChannelId,
                    Name = pc.ChanneName
                }).ToList(),
                ProgrammeWorkflows = pWorkflows.Where(pc => pc.ProgrammeId == p.Id).Select(pc => new RefModel
                {
                    Id = pc.WorkflowDiagramId,
                    Name = pc.WorkflowDiagramName
                }).ToList(),
                NowShowing = p.NowShowing,
                ProgrammeGroupId = p.ProgrammeGroupId,
                ProgrammeGroup = p.ProgrammeGroup,
                ProgrammeGenres = p.ProgrammeGenres.Select(g => new RefModel { Id = g.Id, Name = g.Genre?.Name}).ToArray(),
                NowShowingName = p.NowShowingName,
                StartDateTime = p.StartDateTime,
                EndDateTime = p.EndDateTime
            });

            return Json(rs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> CreateAsync(ProgrammeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var result = new OperationResult();
                    _logger.LogDebug("[Create Programme] Bat dau create");
                    var allowDuplicateName = _contentOptions.SecurityOptions?.AllowDuplicateProgrammeName ?? false;
                    var allowDuplicateCode = _contentOptions.SecurityOptions?.AllowDuplicateProgrammeCode ?? false;
                    _logger.LogDebug($"[Create Programme] Check option allow duplication name = {allowDuplicateName} & code = {allowDuplicateCode}");
                    if (!allowDuplicateName && !string.IsNullOrEmpty(viewModel.Name))
                    {
                        var existName = (await _manager.QueryAsync()).Any(a => a.Name.Equals(viewModel.Name));
                        if (existName)
                        {
                            return JsonResponse(OperationResult.Failed(new Exception("Name already exists")), ActionType.Create, viewModel.Id);
                        }
                    }
                    if (!allowDuplicateCode && !string.IsNullOrEmpty(viewModel.Code))
                    {
                        var existCode = (await _manager.QueryAsync()).Any(a => a.Code.Equals(viewModel.Code));
                        if (existCode)
                        {
                            return JsonResponse(OperationResult.Failed(new Exception("Code already exists")), ActionType.Create, viewModel.Id);
                        }
                    }
                    var (State, Value) = await _manager.CreateAsync(new Programme
                    {
                        Id = viewModel.Id,
                        Name = viewModel.Name,
                        Code = viewModel.Code,
                        Duration = viewModel.Duration.HasValue ? viewModel.Duration.Value : 0,
                        Description = viewModel.Description,
                        Color = viewModel.Color,
                        Disabled = viewModel.Disabled,
                        NowShowing = viewModel.NowShowing,
                        ProgrammeGroupId = viewModel.ProgrammeGroupId,
                        NowShowingName = viewModel.NowShowingName,
                        StartDateTime = viewModel.StartDateTime,
                        EndDateTime = viewModel.EndDateTime,
                        IsUseMultiPlatform = viewModel.IsUseMultiPlatform
                    });
                    result = State;
                    if (State == OperationResult.Success)
                    {
                        if (viewModel.WorkflowIds != null)
                        {

                            _logger.LogDebug("[Create Programme] Create xong Programme, bat dau create ProgrammeWorkflow");
                            foreach (var temp in viewModel.WorkflowIds)
                            {
                                var resultTemp = await _programmeWorkflowStore.AddAsync(new ProgrammeWorkflow
                                {
                                    ProgrammeId = Value.Id,
                                    WorkflowDiagramId = temp
                                });
                                result = resultTemp.State;
                                if (result != OperationResult.Success)
                                {
                                    return JsonResponse(result, ActionType.Create, viewModel.Id);
                                }
                            }
                        }
                        #region Gắn Channel, Genre
                        if (viewModel.ChannelIds?.Any() ?? false)
                        {
                            try
                            {
                                await _programChannelStore.SetChannelsAsync(Value.Id, viewModel.ChannelIds.Select(id => new ProgrammeChannel
                                {
                                    ProgrammeId = Value.Id,
                                    ChannelId = id
                                }));
                            }
                            catch (Exception ex)
                            {
                                return JsonResponse(OperationResult.Failed(ex).ToJsonSafetyResult(), ActionType.Create, viewModel.Id);
                            }
                        }
                        if (viewModel.GenreIds != null && viewModel.GenreIds.Length > 0)
                        {
                            var setGenreResult = await _programmeGenreStore.AddRangeAsync(viewModel.GenreIds.Select(a => new ProgrammeGenre { ProgrammeId = Value.Id, GenreId = a }).ToArray());
                            result = setGenreResult;
                            if (result != OperationResult.Success)
                            {
                                return JsonResponse(result, ActionType.Create, viewModel.Id);
                            }
                        }
                        #endregion
                    }
                    else
                    {
                        return JsonResponse(State, ActionType.Create, viewModel.Id);
                    }
                    return JsonResponse(result, ActionType.Create, viewModel.Id);
                }
                catch (Exception ex)
                {

                    return Json(new JsonResponse("ERROR", ex.Message));
                }
            }
            else
            {
                return Json(ModelState);
            }
        }

        [HttpGet]
        public async Task<IActionResult> DeleteAsync(Guid id)
        {
            try
            {
                var (State, ViewItem) = (await _manager.DeletePreCheckAsync(id));
                if (State == OperationResult.Success)
                {
                    var hasContent = _manager.CheckProgrammeHasContent(id);
                    return View(new DeleteViewModel
                    {
                        Id = ViewItem.Id,
                        Name = ViewItem.Name,
                        Description = ViewItem.Description,
                        Authored = true,
                        HasContent = hasContent
                    });
                }
                else
                {
                    return View(new DeleteViewModel
                    {
                        Authored = false,
                        Message = State.Message
                    });
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        [HttpPost]
        [Permission("Delete")]
        public async Task<IActionResult> DeleteAsync(DeleteViewModel viewModel)
        {
            try
            {
                var result = await _manager.DeleteAsync(viewModel.Id);

                return JsonResponse(result, ActionType.Delete);
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditAsync(Guid id)
        {
            try
            {
                var (State, Value) = await _manager.GetAsync(id);
                var pcs = _programChannelStore.Query().Where(pc => pc.ProgrammeId == id).Select(pc => pc.ChannelId).ToArray();
                return View(new ProgrammeViewModel
                {
                    Id = Value.Id,
                    Name = Value.Name,
                    Code = Value.Code,
                    Duration = Value.Duration,
                    Color = Value.Color,
                    Description = Value.Description,
                    Disabled = Value.Disabled,
                    ChannelIds = pcs,
                    NowShowing = Value.NowShowing,
                    ProgrammeGroupId = Value.ProgrammeGroupId,
                    GenreIds = Value.ProgrammeGenres?.Select(a => a.GenreId)?.ToArray(),
                    NowShowingName = Value.NowShowingName,
                    StartDateTime = Value.StartDateTime,
                    EndDateTime = Value.EndDateTime,
                    IsUseMultiPlatform = Value.IsUseMultiPlatform
                });
            }
            catch (Exception)
            {

                throw;
            }
        }
        [HttpPost]
        [Permission("Edit")]
        public async Task<IActionResult> EditAsync(ProgrammeViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var allowDuplicateName = _contentOptions.SecurityOptions?.AllowDuplicateProgrammeName ?? false;
                    var allowDuplicateCode = _contentOptions.SecurityOptions?.AllowDuplicateProgrammeCode ?? false;
                    _logger.LogDebug($"[Update Programme] Check option allow duplication name = {allowDuplicateName} & code = {allowDuplicateCode}");
                    if (!allowDuplicateName && !string.IsNullOrEmpty(viewModel.Name))
                    {
                        var existName = (await _manager.QueryAsync()).Any(a => !a.Id.Equals(viewModel.Id) && a.Name.Equals(viewModel.Name));
                        if (existName)
                        {
                            return JsonResponse(OperationResult.Failed(new Exception("Name already exists")), ActionType.Edit, viewModel.Id);
                        }
                    }
                    if (!allowDuplicateCode && !string.IsNullOrEmpty(viewModel.Code))
                    {
                        var existCode = (await _manager.QueryAsync()).Any(a => !a.Id.Equals(viewModel.Id) && a.Code.Equals(viewModel.Code));
                        if (existCode)
                        {
                            return JsonResponse(OperationResult.Failed(new Exception("Code already exists")), ActionType.Edit, viewModel.Id);
                        }
                    }
                    var result = await _manager.UpdateAsync(new Programme
                    {
                        Id = viewModel.Id,
                        Name = viewModel.Name,
                        Code = viewModel.Code,
                        Duration = viewModel.Duration.HasValue ? (long)viewModel.Duration.Value : 0,
                        Description = viewModel.Description,
                        Color = viewModel.Color,
                        Disabled = viewModel.Disabled,
                        NowShowing = viewModel.NowShowing,
                        ProgrammeGroupId = viewModel.ProgrammeGroupId,
                        NowShowingName = viewModel.NowShowingName,
                        StartDateTime = viewModel.StartDateTime,
                        EndDateTime = viewModel.EndDateTime,
                        IsUseMultiPlatform = viewModel.IsUseMultiPlatform
                    });
                    if (result != OperationResult.Success)
                    {
                        return JsonResponse(result, ActionType.Edit, viewModel.Id);
                    }
                    _logger.LogDebug("[Update Programme] Update xong programme, bat dau Update ProgrammeWorkflow");
                    var lstProgrammeWorkflow = _programmeWorkflowStore.Query().Where(a => a.ProgrammeId == viewModel.Id)
                        //.Select(a => a.WorkflowDiagramId)
                        .ToList();
                    var programmeWorkflowIds = lstProgrammeWorkflow.Select(a => a.Id);
                    var workflowSelectedIds = lstProgrammeWorkflow.Select(a => a.WorkflowDiagramId);
                    if (viewModel.WorkflowIds != null)
                    {
                        if (lstProgrammeWorkflow.Count > 0)
                        {
                            foreach (var id in viewModel.WorkflowIds)
                            {
                                if (!workflowSelectedIds.Contains(id))
                                {
                                    var resultTemp = await _programmeWorkflowStore.AddAsync(new ProgrammeWorkflow
                                    {
                                        ProgrammeId = viewModel.Id,
                                        WorkflowDiagramId = id,
                                        IsDefault = viewModel.DefaultWorkflowId.HasValue && viewModel.DefaultWorkflowId.Value == id
                                    });
                                    result = resultTemp.State;
                                    if (result != OperationResult.Success)
                                    {
                                        return JsonResponse(result, ActionType.Edit, viewModel.Id);
                                    }
                                }
                            }
                            foreach (var id in workflowSelectedIds)
                            {
                                if (!viewModel.WorkflowIds.Contains(id))
                                {
                                    var wf = _programmeWorkflowStore.Query()
                                        .Where(a => a.WorkflowDiagramId == id && a.ProgrammeId == viewModel.Id).ToList();
                                    foreach (var delObj in wf)
                                    {
                                        result = await _programmeWorkflowStore.DeleteAsync(delObj);
                                        if (result != OperationResult.Success)
                                        {
                                            return JsonResponse(result, ActionType.Edit, viewModel.Id);
                                        }
                                    }
                                }
                                else
                                {
                                    var wf = _programmeWorkflowStore.Query()
                                      .Where(a => a.WorkflowDiagramId == id && a.ProgrammeId == viewModel.Id).ToList();
                                    foreach (var obj in wf)
                                    {
                                        if(id != viewModel.DefaultWorkflowId && obj.IsDefault == true)
                                        {
                                            obj.IsDefault = false;
                                            result = await _programmeWorkflowStore.UpdateAsync(obj);
                                            if (result != OperationResult.Success)
                                            {
                                                return JsonResponse(result, ActionType.Edit, viewModel.Id);
                                            }
                                        }
                                        else if (id == viewModel.DefaultWorkflowId && obj.IsDefault == false)
                                        {
                                            obj.IsDefault = true;
                                            result = await _programmeWorkflowStore.UpdateAsync(obj);
                                            if (result != OperationResult.Success)
                                            {
                                                return JsonResponse(result, ActionType.Edit, viewModel.Id);
                                            }
                                        }
                                       
                                    }
                                }
                            }
                        }
                        else
                        {
                            foreach (var id in viewModel.WorkflowIds)
                            {
                                var tempResult = await _programmeWorkflowStore.AddAsync(new ProgrammeWorkflow
                                {
                                    ProgrammeId = viewModel.Id,
                                    WorkflowDiagramId = id,
                                    IsDefault = viewModel.DefaultWorkflowId.HasValue && viewModel.DefaultWorkflowId.Value == id
                                });
                                result = tempResult.State;
                                if (result != OperationResult.Success)
                                {
                                    return JsonResponse(result, ActionType.Edit, viewModel.Id);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (lstProgrammeWorkflow.Count > 0)
                        {
                            foreach (var id in programmeWorkflowIds)
                            {
                                result = await _programmeWorkflowStore.DeleteByIdAsync(id);
                                if (result != OperationResult.Success)
                                {
                                    return JsonResponse(result, ActionType.Edit, viewModel.Id);
                                }
                            }
                        }
                    }

                    _logger.LogDebug("[Update Programme] Update xong ProgrammeWorkflow, bat dau Update ProgrammeChannel");

                    try
                    {
                        await _programChannelStore.SetChannelsAsync(viewModel.Id, viewModel.ChannelIds?.Select(id => new ProgrammeChannel
                        {
                            ProgrammeId = viewModel.Id,
                            ChannelId = id
                        }) ?? Enumerable.Empty<ProgrammeChannel>());
                    }
                    catch (Exception ex)
                    {
                        return JsonResponse(OperationResult.Failed(ex).ToJsonSafetyResult(), ActionType.Create, viewModel.Id);
                    }

                    _logger.LogDebug("[Update Programme] Update xong ProgrammeChannel, bat dau Update ProgrammeGenre");
                    var updateProgrammeGenreResult = await _programmeGenreStore.UpdateRangeAsync(viewModel.Id, viewModel.GenreIds);
                    result = updateProgrammeGenreResult;
                    if (result != OperationResult.Success)
                    {
                        return JsonResponse(result, ActionType.Create, viewModel.Id);
                    }
                    return JsonResponse(result, ActionType.Edit, viewModel.Id);

                }
                catch (Exception ex)
                {
                    return JsonResponse(OperationResult.Failed(ex), ActionType.Edit, viewModel.Id);
                }
            }
            else
            {
                return JsonResponse(StatusType.ERROR, ModelState);
            }
        }
        [HttpPost]
        [Permission("Edit")]
        public async Task<IActionResult> SetDisableAsync(Guid id)
        {
            try
            {
                var (State, Value) = await _manager.GetAsync(id);
                if (State == OperationResult.Success)
                {
                    var model = Value;
                    model.Disabled = true;
                    var result = await _manager.UpdateAsync(model);
                    return JsonResponse(result, ActionType.Edit, id);
                }
                else
                {
                    return JsonResponse(State, ActionType.Edit, id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public async Task<IActionResult> GetAllWorkflowAsync([DataSourceRequest] DataSourceRequest request)
        {
            var assetTypes = _workflowDiagramStore.Query().OrderBy(a => a.Name);

            var dataSourceResult = await assetTypes.ToDataSourceResultAsync(request);

            return Json(dataSourceResult);
        }

        [HttpGet]
        [Permission(nameof(Create))]
        public async Task<IActionResult> AttachProgrammeAsync(Guid id)
        {
            try
            {
                var result = await _workflowDiagramStore.GetByIdAsync(id);

                if (result == null)
                {
                    return NotFound();
                }

                return View(result);

            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
            catch (Exception ex)
            {
                ViewBag.Notice = AlertModel.Error(ex.Message);
                return View(new WorkflowDiagram());
            }
        }

        [HttpPost]
        [Permission(nameof(Create))]
        public async Task<IActionResult> AttachProgrammeAsync(WorkflowProgrammesViewModel workflowProgrammesViewModel)
        {
            var result = new OperationResult();
            if (ModelState.IsValid)
            {
                try
                {
                    _logger.LogDebug("[AttachProgramme] Bat dau kiem tra ProgrammeWorkflow nao khong duoc gan de xoa");
                    var lstProgrammeWorkflow = _programmeWorkflowStore.Query().Where(a => a.WorkflowDiagramId == workflowProgrammesViewModel.WorkflowId && workflowProgrammesViewModel.AllProgrammeIds.Contains(a.ProgrammeId)).ToList();
                    if (lstProgrammeWorkflow.Count > 0)
                    {
                        foreach (var temp in lstProgrammeWorkflow)
                        {
                            if (workflowProgrammesViewModel.ProgrammeIds == null)
                            {
                                if (workflowProgrammesViewModel.AllProgrammeIds.Contains(temp.ProgrammeId))
                                {
                                    await _programmeWorkflowStore.DeleteByIdAsync(temp.Id);
                                }
                            }
                            else
                            {
                                if (!workflowProgrammesViewModel.ProgrammeIds.Contains(temp.ProgrammeId))
                                {
                                    await _programmeWorkflowStore.DeleteByIdAsync(temp.Id);
                                }
                            }
                        }
                    }
                    _logger.LogDebug("[AttachProgramme] Xoa xong, Bat dau kiem tra ton tai ProgrammeWorkflow");
                    if (workflowProgrammesViewModel.ProgrammeIds != null)
                    {
                        if (workflowProgrammesViewModel.ProgrammeIds.Count() > 0)
                        {
                            foreach (var temp in workflowProgrammesViewModel.ProgrammeIds)
                            {
                                if (_programmeWorkflowStore.Query()
                                    .Where(a => a.WorkflowDiagramId == workflowProgrammesViewModel.WorkflowId && a.ProgrammeId == temp)
                                    .Count() > 0)
                                {
                                    continue;
                                }
                                else
                                {
                                    await _programmeWorkflowStore.AddAsync(new ProgrammeWorkflow
                                    {
                                        WorkflowDiagramId = workflowProgrammesViewModel.WorkflowId,
                                        ProgrammeId = temp
                                    });
                                }
                            }
                        }
                    }
                    _logger.LogDebug("[AttachProgramme] Tạo xong ProgrammeWorkflow");

                    result = OperationResult.Success;
                }
                catch (Exception ex)
                {
                    result = OperationResult.Failed(ex);
                }
            }
            else
            {
                result = OperationResult.Failed(new Exception(ModelState.ToString()));
            }
            return Json(result);
        }

        [HttpGet]
        [Permission(nameof(IndexAsync))]
        public JsonResult GetAttachedProgramme(Guid workflowId)
        {
            try
            {
                var result = _programmeWorkflowStore.Query().Where(a => a.WorkflowDiagramId == workflowId);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(OperationResult.Failed(ex));
            }
        }
    }
}
