using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Content.Core.Data
{
    public partial class ContentChannelLock
    {
        public Guid Id { get; set; }
        public Guid ContentId { get; set; }
        public Guid ChannelId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<Guid> LstTimeBandBaseNoLockId { get; set; }
        public List<string> LstTimeBandBaseNoLockName { get; set; }       

    }
}
