using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class VersionViewModel
    {
        public Guid Id { get; set; }
        public Guid AssetId { get; set; }
        public Guid SceneId { get; set; }        
        public int Versions { get; set; }
        public bool Active { get; set; }
        public DateTime CreateTime { get; set; }
        
    }
}