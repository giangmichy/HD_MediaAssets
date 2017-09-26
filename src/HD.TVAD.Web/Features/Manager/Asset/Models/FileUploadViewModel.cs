using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class FileUploadViewModel
    {
        public int? FileTypeId { get; set; }
        public string FileTypeName { get; set; }
        public string FileTypeDescription { get; set; }        
        public string FileExtensionsStr { get; set; }
        public List<IFormFile> Files { get; set; }
        public string TextContent { get; set; }
        public Guid AssetId { get; set; }
        public int? Version { get; set; }
    }
}