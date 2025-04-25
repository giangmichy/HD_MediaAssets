using Juice;
using MediatR;

namespace HD.Station.Contents.Notification.Commands
{
    public class GetApproversEmailCommand : IRequest<IOperationResult<IEnumerable<string>>>
    {
        public Guid ContentId { get; set; }
        public string ActivityKey { get; set; }
    }
}
