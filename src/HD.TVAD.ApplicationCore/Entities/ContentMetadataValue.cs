using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadataValue
    {
        public Guid Id { get; set; }   
        public string Label { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public Guid ContentMetadataFieldId { get; set; }        
        public Guid? ParentId { get; set; }
    }
}
