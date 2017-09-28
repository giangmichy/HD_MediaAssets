using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadataInfo
    {
        public ContentMetadataInfo()
        {
            ContentMetadataProfileFields = new HashSet<ContentMetadataProfileField>();
            ContentMetadataValues = new HashSet<ContentMetadataValue>();
            ContentMetadatas = new HashSet<ContentMetadata>();
        }
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string Prompt { get; set; }
        public string Description { get; set; }
        public Guid? ContentMetadataTypeId { get; set; }
        public string DefaultValue { get; set; }
        public string TagAttributes { get; set; }        
        public bool Disabled { get; set; }
        public string SqlValueOption { get; set; }
        public string SqlValueSet { get; set; }
        public string EnumType { get; set; }
        public bool IsContentField { get; set; }
        public string PartialName { get; set; }

        public virtual ICollection<ContentMetadataProfileField> ContentMetadataProfileFields { get; set; }
        public virtual ICollection<ContentMetadataValue> ContentMetadataValues { get; set; }
        public virtual ICollection<ContentMetadata> ContentMetadatas { get; set; }
        public virtual ContentMetadataType ContentMetadataType { get; set; }
    }
}
