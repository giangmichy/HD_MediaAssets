using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Content.Core.Data
{
    public partial class TimeBand
    {
        public Guid Id { get; set; }

        public virtual ICollection<ContentTimeBandLock> ContentTimeBandLocks { get; set; }
        public virtual TimeBandBase TimeBandBase { get; set; }
        public string TimeBandName { get; set; }
        
    }

}
