using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.MediaAssets.Web.Models
{
    public class ContentMetadataInfoViewModel
    {        
        public Guid? Id { get; set; }         
        public string Name { get; set; }
        public string Prompt { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
        public Guid? ContentMetadataTypeId { get; set; }
        public string ContentMetadataTypeName { get; set; }
        public string DefaultValue { get; set; }
        public string TagAttributes { get; set; }
        public string EnumType { get; set; }
        public bool Disabled { get; set; }
        public string SqlValueOption { get; set; }
        public string SqlValueSet { get; set; }
        public bool IsContentField { get; set; }
        public string PartialName { get; set; }
    }
}