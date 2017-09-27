using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class ContentMetadataValueViewModel
    {        
        public Guid? Id { get; set; }        
        public string Label { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public Guid? ContentMetadataInfoId { get; set; }
        public string ContentMetadataInfoName { get; set; }
        public string ParentName { get; set; }
        public Guid? ParentId { get; set; }
    }
}