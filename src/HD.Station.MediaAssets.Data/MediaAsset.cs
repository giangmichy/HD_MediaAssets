using System;
using System.Collections.Generic;

namespace HD.Station.MediaAssets.Data
{
    public partial class MediaAsset:Core.Data.MediaAsset
    {
        public MediaAsset()
        {
            Asset = new HashSet<Asset>();
        }
        public virtual ICollection<Asset> Asset { get; set; }
    }
}
