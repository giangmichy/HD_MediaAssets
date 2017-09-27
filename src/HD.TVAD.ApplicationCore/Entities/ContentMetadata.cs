using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadata
    {
        public Guid Id { get; set; }        
        public Guid ContentMetadataInfoId { get; set; }
        public Guid? ContentMetadataValueId { get; set; }
        public string RawValue { get; set; }
        public Guid ContentId { get; set; }
    }
}
