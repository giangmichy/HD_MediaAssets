using HD.Station.Contents.Notification.Commands;
using HD.Station.Contents.Stores;
using HD.Workflow.Extensions.Notification;
using Juice;
using MediatR;

namespace HD.Station.Contents.Notification.CommandHandlers
{
    internal class GetApproversEmailCommandHandler : IRequestHandler<GetApproversEmailCommand, IOperationResult<IEnumerable<string>>>
    {
        private readonly WorkflowNotificationHelper _workflowNotificationHelper;
        private readonly IContentStore _contentStore;

        public GetApproversEmailCommandHandler(WorkflowNotificationHelper workflowNotificationHelper, IContentStore contentStore)
        {
            _workflowNotificationHelper = workflowNotificationHelper;
            _contentStore = contentStore;
        }

        public async Task<IOperationResult<IEnumerable<string>>> Handle(GetApproversEmailCommand request, CancellationToken cancellationToken)
        {
            var content = await _contentStore.ReadByIdAsync(request.ContentId);
            if (content == null)
            {
                return Juice.OperationResult.Failed<IEnumerable<string>>("Content not found");
            }
            var users = await _workflowNotificationHelper.GetUsersShouldApproveContentAsync(content, request.ActivityKey);
            return Juice.OperationResult.Result(users
                .Where(u => !string.IsNullOrEmpty(u.Email) && u.EmailConfirmed)
                .Select(u => u.Email));
        }
    }
}
