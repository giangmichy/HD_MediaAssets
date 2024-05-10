using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HD.Station.Contents
{
    public class RequestFilterModel
    {
        public string? PropertyName { get; set; }
        public string? PropertyValue {  get; set; }
    }
    public class MetadataOption
    {
        public string? Value { get; set; }
        public string? Text { get; set; }
    }
}
