using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class UploadViewModel
    {
        public Guid VersionId { get; set; }
        public int Version { get; set; }        
        public Guid AssetId { get; set; }
        public string AssetName { get; set; }
        public Guid SceneId { get; set; }
        public DateTime CreateTime { get; set; }
        public bool Active { get; set; }
    }
}