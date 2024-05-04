using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.Contents
{
    public class ContentColumnModel
    {
        public string FieldName { get; set; }
        public string Title { get; set; }
        public int? Width { get; set; }
        public bool Locked { get; set; }
        public string Formatter { get; set; }
        public bool Hidden { get; set; }
        public bool ContentField { get; set; } = true;
        public int? Order { get; set; }
        public string Style { get; set; }
        public bool? Searchable { get; set; }
        public List<MetadataOption> MetadataOptions { get; set; }
    }
}
