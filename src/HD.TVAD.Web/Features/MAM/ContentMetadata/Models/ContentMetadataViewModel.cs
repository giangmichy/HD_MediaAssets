using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class ContentMetadataViewModel
    {        
        public Guid? Id { get; set; }       
        public string RawValue { get; set; }        
        public Guid ContentMetadataInfoId { get; set; }
        public string ContentMetadataInfoName { get; set; }
        public string ContentMetadataValueLabel { get; set; }
        public Guid? ContentMetadataValueId { get; set; }
        public string ContentName { get; set; }
        public Guid ContentId { get; set; }
    }
}