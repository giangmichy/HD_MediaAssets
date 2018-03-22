using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Content.Core.Data
{
    public partial class TimeBandBase
    {
        public TimeBandBase()
        {
            AssetChannelLockTimeBandBaseNoLocks = new HashSet<ContentChannelLockTimeBandBaseNoLock>();            
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Guid? ParentId { get; set; }

        public virtual ICollection<ContentChannelLockTimeBandBaseNoLock> AssetChannelLockTimeBandBaseNoLocks { get; set; }
        public virtual Channel Channels { get; set; }        

        public virtual TimeBand TimeBands { get; set; }
        public virtual TimeBandBase Parent { get; set; }
        public virtual ICollection<TimeBandBase> InverseParent { get; set; }
    }
}
