using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Juice;
using MediatR;

namespace HD.Station.Contents.Notification.Commands
{
    public class GetApprovedOrApproversEmailCommand: IRequest<IOperationResult<IEnumerable<string>>>
    {
        public Guid ContentId { get; set; }
        public Guid[] Providers { get; set; }
    }
}
