using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class AssetChannelLock
    {
        public AssetChannelLock()
        {
            AssetChannelLockTimeBandBaseNoLocks = new HashSet<AssetChannelLockTimeBandBaseNoLock>();
        }

        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public Guid ChannelId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public virtual ICollection<AssetChannelLockTimeBandBaseNoLock> AssetChannelLockTimeBandBaseNoLocks { get; set; }
        public virtual Content Asset { get; set; }
        public virtual Channel Channel { get; set; }
    }
}
