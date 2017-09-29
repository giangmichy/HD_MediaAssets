using System;
using System.Collections.Generic;

namespace HD.MediaAssets.ApplicationCore.Entities.MediaAsset
{
    public partial class Scene
    {
        public Scene()
        {
            
        }
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public Guid? UserId { get; set; }
        public long StartOffset { get; set; }
        public long Duration { get; set; }
        public string Text { get; set; }
        public DateTime LastEdited { get; set; }
    }
}
