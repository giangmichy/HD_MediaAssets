using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Contents.Notification.Commands;
using HD.Station.Contents.Stores;
using HD.Workflow;
using HD.Workflow.Extensions.Notification;
using Juice;
using MediatR;
using Microsoft.Extensions.Options;

namespace HD.Station.Contents.Notification.CommandHandlers
{
    internal class GetApprovedOrApproversEmailCommandHandler: IRequestHandler<GetApprovedOrApproversEmailCommand, IOperationResult<IEnumerable<string>>>
    {
        private readonly WorkflowNotificationHelper _workflowNotificationHelper;
        private readonly IWorkflowStore _workflowStore;
        private readonly IContentStore _contentStore;
        private readonly WorkflowNotificationOptions _options;

        public GetApprovedOrApproversEmailCommandHandler(
            WorkflowNotificationHelper workflowNotificationHelper, IWorkflowStore workflowStore,
            IOptionsSnapshot<WorkflowNotificationOptions> options,
            IContentStore contentStore)
        {
            _workflowNotificationHelper = workflowNotificationHelper;
            _workflowStore = workflowStore;
            _contentStore = contentStore;
            _options = options.Value;
        }

        public async Task<IOperationResult<IEnumerable<string>>> Handle(GetApprovedOrApproversEmailCommand request, CancellationToken cancellationToken)
        {
            var content = await _contentStore.ReadByIdAsync(request.ContentId);
            if (content == null)
            {
                return Juice.OperationResult.Failed<IEnumerable<string>>("Content not found");
            }
            var workflow = await _workflowStore.FindAsync(request.ContentId, ExternalType.Content);
            if (workflow == null)
            {
                return Juice.OperationResult.Failed<IEnumerable<string>>("Workflow not found");
            }
            if(request.Providers.Length == 0)
            {
                request.Providers = _options.MediaCensorProviders;
            }
            var users = await _workflowNotificationHelper.GetUsersApprovedContentOrShouldApproveContentAsync(content,
                workflow.WorkflowDiagramVersionId, request.Providers.ToList());
            return Juice.OperationResult.Result(users
                .Where(u => !string.IsNullOrEmpty(u.Email) && u.EmailConfirmed)
                .Select(u => u.Email));
        }
    }
}
