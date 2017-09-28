using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class AssetTimeBandLock
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public Guid TimeBandId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public virtual Content Asset { get; set; }
        public virtual TimeBand TimeBand { get; set; }
    }
}
