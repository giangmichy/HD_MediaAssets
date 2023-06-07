using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Notification.Assets
{
    public class ContentChangeEvent : NotificationEvent
    {
        public Dictionary<string,object?> ChangedProperties { get; set; }
        public Guid ContentId { get; set; }
        public Dictionary<string, object?> ChangedFields { get; set; }
    }
}
