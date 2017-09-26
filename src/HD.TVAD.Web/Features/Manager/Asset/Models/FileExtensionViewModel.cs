using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class FileExtensionViewModel
    {
        public Guid Id { get; set; }
        public string Extension { get; set; }
        public string Description { get; set; }        
    }
}