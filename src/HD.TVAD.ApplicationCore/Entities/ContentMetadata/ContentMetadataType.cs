using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadataType
    {
        public ContentMetadataType()
        {
            ContentMetadataInfos = new HashSet<ContentMetadataInfo>();
        }
        public Guid Id { get; set; }        
        public string Name { get; set; }
        public string Description { get; set; }
        public string HtmlTag { get; set; }     
        
        public virtual ICollection<ContentMetadataInfo> ContentMetadataInfos { get; set; }
    }
}
