using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class ContentMetadataViewModel
    {        
        public Guid? Id { get; set; }
        public string ContentName { get; set; }
        public Guid ContentId { get; set; }
        public string ContentMetadataValueLabel { get; set; }
        public string ContentMetadataValueValue { get; set; }
        public string ContentMetadataValueDescription { get; set; }
        public string ContentMetadataValueParentName { get; set; }
        public Guid? ContentMetadataValueParentId { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
        public Guid? ContentMetadataTypeId { get; set; }
        public string ContentMetadataTypeName { get; set; }
        public string DefaultValue { get; set; }
        public string Mask { get; set; }
        public string Pattern { get; set; }
        public bool Disabled { get; set; }
        public string ValueOptionSql { get; set; }
        public string SetValueSql { get; set; }
        public bool IsContentField { get; set; }
    }
}