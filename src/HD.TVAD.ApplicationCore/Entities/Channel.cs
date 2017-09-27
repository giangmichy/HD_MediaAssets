using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class Channel
    {
        public Channel()
        {
            AssetChannelLocks = new HashSet<AssetChannelLock>();
        }

        public Guid Id { get; set; }

        public virtual ICollection<AssetChannelLock> AssetChannelLocks { get; set; }
        public virtual TimeBandBase TimeBandBase { get; set; }
    }
}
