using System;
using System.Collections.Generic;
using System.Text;

namespace HD.MediaAssets.ApplicationCore.Entities
{
    public partial class ContentMetadataInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
        public Guid? ContentMetadataTypeId { get; set; }
        public string DefaultValue { get; set; }
        public string Mask { get; set; }
        public string Pattern { get; set; }
        public bool Disabled { get; set; }
        public string ValueOptionSql { get; set; }
        public string SetValueSql { get; set; }
        public bool IsContentField { get; set; }
    }
}
