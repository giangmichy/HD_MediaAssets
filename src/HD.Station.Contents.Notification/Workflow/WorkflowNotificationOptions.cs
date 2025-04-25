using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Workflow.Extensions.Notification
{
    public class WorkflowNotificationOptions
    {
        public bool MAMApproval { get; set; }
        public string? AppUrl { get; set; }
        public Guid[] MediaCensorProviders { get; set; } = Array.Empty<Guid>();
    }
}
