using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadataValue
    {
        public ContentMetadataValue()
        {
            ContentMetadatas = new HashSet<ContentMetadata>();
        }
        public Guid Id { get; set; }   
        public string Label { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public Guid ContentMetadataInfoId { get; set; }        
        public Guid? ParentId { get; set; }

        public virtual ContentMetadataInfo ContentMetadataInfo { get; set; }
        public virtual ICollection<ContentMetadata> ContentMetadatas { get; set; }
        public virtual ContentMetadataValue ParentContentMetadataVal { get; set; }
        public virtual ICollection<ContentMetadataValue> GroupParentContentMetadataVal { get; set; }
    }
}
