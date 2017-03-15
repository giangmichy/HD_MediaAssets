using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HD.Station.Areas.Systems.Models.ContentMetadataFields
{
    public class ContentMetadataValueOptionViewModel
    {
        public Guid Id { get; set; }
        public Guid? ContentMetadataFieldId { get; set; }
        public string Value { get; set; }
        public string Label { get; set; }
    }
}
