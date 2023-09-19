using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HD.Station.Notification;

namespace HD.Station.Contents.Integration
{
    public class ContentIntegrationNoticeProcessor : NotificationProcessor<ContentEvent, NotificationProcessingContext>
    {
        protected override Task ProcessNoticeAsync(NotificationProcessingContext context)
        {
            return Task.CompletedTask;
        }
    }
}
