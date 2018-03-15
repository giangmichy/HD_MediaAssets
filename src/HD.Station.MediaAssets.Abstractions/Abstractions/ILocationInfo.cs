using System;
using System.Collections.Generic;
using System.Text;

namespace HD.Station.MediaAssets
{
    public interface ILocationInfo
    {
        string Name { get; set; }        
        string Path { get; set; }
        bool Readable { get; set; }
        bool Writeable { get; set; }
        AccessType AccessType { get; set; }
    }
}
