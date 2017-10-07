using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{   
    public class VersionViewModel
    {
        public Guid AssetId { get; set; }
        public Guid SceneId { get; set; }
        public int Version { get; set; }
        public bool Active { get; set; }
        public long StartFrame { get; set; }
        public long Duration { get; set; }
    }   
}