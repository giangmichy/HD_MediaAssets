using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class TimeBand
    {
        public TimeBand()
        {
            AssetTimeBandLocks = new HashSet<AssetTimeBandLock>();
            PositionRates = new HashSet<PositionRate>();
            TimeBandDays = new HashSet<TimeBandDay>();
            TimeBandDescriptions = new HashSet<TimeBandDescription>();
            TimeBandPrices = new HashSet<TimeBandPrice>();
            TimeBandSlices = new HashSet<TimeBandSlice>();
            TimeBandTimes = new HashSet<TimeBandTime>();
        }

        public Guid Id { get; set; }

        public virtual ICollection<AssetTimeBandLock> AssetTimeBandLocks { get; set; }
        public virtual ICollection<PositionRate> PositionRates { get; set; }
        public virtual ICollection<TimeBandDay> TimeBandDays { get; set; }
        public virtual ICollection<TimeBandDescription> TimeBandDescriptions { get; set; }
        public virtual ICollection<TimeBandPrice> TimeBandPrices { get; set; }
        public virtual ICollection<TimeBandSlice> TimeBandSlices { get; set; }
        public virtual ICollection<TimeBandTime> TimeBandTimes { get; set; }
        public virtual TimeBandBase TimeBandBase { get; set; }
    }
}
