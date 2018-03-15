using System;
using System.Collections.Generic;

namespace HD.Station.MediaAssets.Core.Data
{
    public class MediaAsset
    {
        public MediaAsset()
        {
        }

        public Guid Id { get; set; }
        public long? Duration { get; set; }
        public long? Timecode { get; set; }
        public int? FramerateNumerator { get; set; }
        public int? FramerateDemoniator { get; set; }
        public string ContainerFormat { get; set; }
        public long? MarkIn { get; set; }
        public long? MarkOut { get; set; }
        public string Content { get; set; }

    }
}
