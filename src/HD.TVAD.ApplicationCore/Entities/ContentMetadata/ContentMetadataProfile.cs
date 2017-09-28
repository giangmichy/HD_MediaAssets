using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadataProfile
    {
        public ContentMetadataProfile()
        {
            ContentMetadataFieldsets = new HashSet<ContentMetadataFieldset>();
        }
        public Guid Id { get; set; }        
        public string Name { get; set; }     
        
        public virtual ICollection<ContentMetadataFieldset> ContentMetadataFieldsets { get; set; }
    }
}
