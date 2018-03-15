using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets.Core.Data
{
    public class LocationAccess:ILocationInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; }        
        public string Path { get; set; }
        public bool Readable { get; set; }
        public bool Writeable { get; set; }
        public virtual AccessType AccessType { get; set; }
    }
}
