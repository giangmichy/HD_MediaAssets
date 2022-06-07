using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using HD.Station.ComponentModel;
using HD.Station.Contents.Data;
using HD.Station.Metadata.V2;
using HD.Workflow;
using HD.Workflow.Core;
using Microsoft.Extensions.Primitives;

namespace HD.Station.Contents.Metadata
{
    public class WorkflowFieldProvider : FieldProvider<Content>
    {
        public override bool HasCustomValue => true;

        public override bool HasValueOptions => true;

        private readonly IContentsManager _contentsManager;
        private readonly IWorkflowDiagramStore _diagramStore;
        private readonly IWorkflowService _workflowService;

        public WorkflowFieldProvider(IWorkflowDiagramStore diagramStore, IWorkflowService workflowService, IContentsManager contentsManager)
        {
            _diagramStore = diagramStore;
            _workflowService = workflowService;
            _contentsManager = contentsManager;
        }

        public override string ReferencedFieldName => "Content.WorkflowId";

        public override async Task<StringValues> GetValueAsync(ClaimsPrincipal user, Content model, string culture)
        {
            try
            {
                var x = await _diagramStore.GetWorkflowDiagramByExternalIdAsync(model.Id);
                if (x != null) { return new StringValues(x.Id.ToString()); }
            }
            catch (Exception)
            {

            }
            return new StringValues(Guid.Empty.ToString());
        }



        public override async Task<IEnumerable<ValueOption>> GetValueOptionsAsync(ClaimsPrincipal user, Content model, string culture, FormMode mode)
        {
            if (model != null && model.ProgrammeId != Guid.Empty)
            {
                var wfIds = (await _contentsManager.GetWorkflowsWithProgrammeAsync(model.ProgrammeId)).OrderBy(a => a.Name);

                List<ValueOption> wfSelectItems = new List<ValueOption>();
                if (wfIds.Count() > 0)
                {
                    wfSelectItems.AddRange(wfIds.Select(a => new ValueOption { Value = a.Id.ToString(), Text = a.Name }));
                }

                var attachedDiagram = await _diagramStore.GetWorkflowDiagramByExternalIdAsync(model.Id);
                if (attachedDiagram != null && !wfIds.Any(w => w.Id == attachedDiagram.Id))
                {
                    wfSelectItems.Add(new ValueOption { Value = attachedDiagram.Id.ToString(), Text = attachedDiagram.Name });
                }

                return wfSelectItems;
            }
            return new ValueOption[0];
        }

        public override async Task SetValueAsync(ClaimsPrincipal user, Content model, StringValues value, string culture, FormMode mode)
        {
            Guid diagramId;
            try
            {
                diagramId = value.Count > 0 ? Guid.Parse(value[0].ToString()) : Guid.Empty;
            }
            catch (Exception ex)
            {
                throw new Exception("Workflow diagram id is invalid", ex);
            }
            if (diagramId == Guid.Empty && mode == FormMode.Create)
            {
                throw new Exception("Workflow diagram id is required");
            }

            if (mode == FormMode.Create)
            {
                var x = await _workflowService.WorkflowAttachAsync(model.Id, diagramId);
                if (x.State != TaskState.Succeeded)
                {
                    throw new Exception($"Failed to attach workflow. {x.Message}");
                }
            }
            else
            {
                var wf = await _diagramStore.GetWorkflowDiagramByExternalIdAsync(model.Id);
                if (wf == null)
                {
                    var x = await _workflowService.WorkflowAttachAsync(model.Id, diagramId);
                    if (x.State != TaskState.Succeeded)
                    {
                        throw new Exception($"Failed to attach workflow. {x.Message}");
                    }
                }
            }

        }

    }
}
