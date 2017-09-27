using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadataProfileField
    {
        public Guid Id { get; set; }        
        public Guid ContentMetadataInfoId { get; set; }
        public Guid ContentMetadataProfileId { get; set; }
        public int OrderNumber { get; set; }
        public bool Visible { get; set; }
        public bool Enable { get; set; }
        public bool Searchable { get; set; }
        public bool Sortable { get; set; }
    }
}
