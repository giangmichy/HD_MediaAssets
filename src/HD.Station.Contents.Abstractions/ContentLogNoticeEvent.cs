using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents
{
    public class ContentLogNoticeEvent : NotificationEvent
    {
        public Guid ContentId { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? User { get; set; }
       
    }
}
