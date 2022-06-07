using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using HD.Data;

namespace HD.Station.Contents.Data {
    public partial class AssetViewModel {
        public Guid AssetId { get; set; }
        public Guid AssetTypeId { get; set; }
        public string AssetTypeName { get; set; }
        public Guid ContentId { get; set; }
        public string Name { get; set; }
        public long? Duration { get; set; }        
        public long? Timecode { get; set; }
        public long? MarkIn { get; set; }
        public long? MarkOut { get; set; }
        public int? FramerateNumerator { get; set; }
        public int? FramerateDemoniator { get; set; }
        public List<string> UncPaths { get; set; }

        public bool IsActive { get; set; }
    }
}
