using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets.Core.Data
{
    public class AssetPart: Asset
    {
        public Guid ReferenceAssetId { get; set; }
        public int ReferenceIndex { get; set; }
        public long ReferenceStartByteOffset { get; set; }
        public bool IsSequence { get; set; }
    }
}
