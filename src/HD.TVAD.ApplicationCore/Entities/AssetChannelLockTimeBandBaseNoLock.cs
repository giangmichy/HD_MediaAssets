using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class AssetChannelLockTimeBandBaseNoLock
    {
        public Guid LockId { get; set; }
        public Guid TimeBandBaseId { get; set; }

        public virtual AssetChannelLock Lock { get; set; }
        public virtual TimeBandBase TimeBandBase { get; set; }
    }
}
