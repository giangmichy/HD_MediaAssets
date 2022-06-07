using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Workflow.Extensions.Notification
{
    public class WorkflowNoticeData
    {
        public OptionCollection Parameters { get; set; }
        public Guid ActivityId { get; set; }
        public string ActivityKey { get; set; }
        public TaskState State { get; set; }
        public Guid ExternalId { get; set; }
		public ExternalType ExternalType { get; set; }
        public Guid WorkflowId { get; set; }
        public string Note { get; set; }
        public TaskState InvokeState { get; set; }
		public string ActivityName { get; set; }
		public string ActivityDescription { get; set; }
    }
}
