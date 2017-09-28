using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadataFieldset
    {
        public ContentMetadataFieldset()
        {
            ContentMetadataProfileFields = new HashSet<ContentMetadataProfileField>();
        }
        public Guid Id { get; set; }        
        public string Name { get; set; }
        public string Description { get; set; }        
        public Guid ContentMetadataProfileId { get; set; }
        public string PartialName { get; set; }

        public virtual ContentMetadataProfile ContentMetadataProfile { get; set; }
        public virtual ICollection<ContentMetadataProfileField> ContentMetadataProfileFields { get; set; }
    }
}
