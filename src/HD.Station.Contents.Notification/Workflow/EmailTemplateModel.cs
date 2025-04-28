
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace HD.Workflow.Extensions.Notification
{
	public class EmailTemplateModel
	{
		public string Event { get; set; }
        public string ContentName { get; set; }
		public string User { get; set; }
		public string Description { get; set; }
        public string IPAddress { get; set; }
		public DateTimeOffset Time { get; set; }
		public string Culture { get; set; }
		public string TimezoneId { get; set; }
		public string Url { get; set; }
	}
}
